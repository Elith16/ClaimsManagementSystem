using Claims.Api.Data;
using Claims.Api.DTOs;
using Claims.Api.Enums;
using Claims.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Services
{
    public class ClaimService
    {
        private readonly ClaimsDbContext _context;

        public ClaimService(ClaimsDbContext context)
        {
            _context = context;
        }

        // Create a new claim
        public async Task<ClaimResponseDto> CreateClaimAsync(
            CreateClaimDto dto, int claimantId)
        {
            var claimant = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Id == claimantId &&
                    u.Role == UserRole.Claimant);

            if (claimant == null)
            {
                throw new InvalidOperationException(
                    "Invalid claimant.");
            }

            if (!dto.IncidentDate.HasValue ||
                dto.IncidentDate.Value.Date > DateTime.UtcNow.Date)
            {
                throw new InvalidOperationException(
                    "Invalid incident date.");
            }

            var claim = new Claim
            {
                ClaimNumber = $"CLM-{Guid.NewGuid():N}",
                ClaimType = dto.ClaimType.Trim(),
                Description = dto.Description.Trim(),
                IncidentDate = dto.IncidentDate.Value,
                ClaimAmount = dto.ClaimAmount,
                Currency = dto.Currency.Trim().ToUpperInvariant(),
                ClaimantId = claimantId,
                Status = ClaimStatus.Submitted,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            _context.ClaimHistories.Add(new ClaimHistory
            {
                ClaimId = claim.Id,
                PreviousStatus = null,
                NewStatus = ClaimStatus.Submitted,
                ChangedByUserId = claimantId,
                Remarks = "Claim submitted.",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return await MapClaimAsync(claim);
        }

        // Retrieve claims visible to the current user
        public async Task<List<ClaimResponseDto>> GetClaimsAsync(
            int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                throw new InvalidOperationException(
                    "Invalid user.");
            }

            var query = _context.Claims.AsNoTracking();

            if (user.Role == UserRole.Claimant)
            {
                query = query.Where(c =>
                    c.ClaimantId == userId);
            }
            else if (user.Role != UserRole.ClaimsOfficer)
            {
                throw new UnauthorizedAccessException();
            }

            var claims = await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var result = new List<ClaimResponseDto>();

            foreach (var claim in claims)
            {
                result.Add(await MapClaimAsync(claim));
            }

            return result;
        }

        // Retrieve a specific claim
        public async Task<ClaimResponseDto?> GetClaimByIdAsync(
            int claimId, int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                throw new InvalidOperationException(
                    "Invalid user.");
            }

            var claim = await _context.Claims.FindAsync(claimId);

            if (claim == null)
            {
                return null;
            }

            if (user.Role != UserRole.ClaimsOfficer &&
                !(user.Role == UserRole.Claimant &&
                  claim.ClaimantId == userId))
            {
                throw new UnauthorizedAccessException();
            }

            return await MapClaimAsync(claim);
        }

        // Assign a claim to a claims officer
        public async Task<ClaimResponseDto> AssignClaimAsync(
            int claimId, AssignClaimDto dto, int userId)
        {
            var officer = await _context.Users.FindAsync(userId);

            if (officer == null ||
                officer.Role != UserRole.ClaimsOfficer)
            {
                throw new UnauthorizedAccessException(
                    "Only claims officers can assign claims.");
            }

            var assignedOfficer = await _context.Users
                .FindAsync(dto.AssignedOfficerId);

            if (assignedOfficer == null ||
                assignedOfficer.Role != UserRole.ClaimsOfficer)
            {
                throw new InvalidOperationException(
                    "Invalid assigned officer.");
            }

            var claim = await _context.Claims.FindAsync(claimId)
                ?? throw new KeyNotFoundException("Claim not found.");

            if (claim.Status != ClaimStatus.Submitted ||
                claim.AssignedOfficerId.HasValue)
            {
                throw new InvalidOperationException(
                    "This claim is not available for assignment.");
            }

            var previousStatus = claim.Status;

            claim.AssignedOfficerId = dto.AssignedOfficerId;
            claim.Status = ClaimStatus.UnderReview;
            claim.UpdatedAt = DateTime.UtcNow;

            _context.ClaimHistories.Add(new ClaimHistory
            {
                ClaimId = claim.Id,
                PreviousStatus = previousStatus,
                NewStatus = claim.Status,
                ChangedByUserId = userId,
                Remarks = $"Claim assigned to {assignedOfficer.FullName}.",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return await MapClaimAsync(claim);
        }

        // Update the status of a claim
        public async Task<ClaimResponseDto> UpdateClaimStatusAsync(
            int claimId, UpdateClaimStatusDto dto, int userId)
        {
            var officer = await _context.Users.FindAsync(userId);

            if (officer == null ||
                officer.Role != UserRole.ClaimsOfficer)
            {
                throw new UnauthorizedAccessException(
                    "Only claims officers can update claim status.");
            }

            var claim = await _context.Claims.FindAsync(claimId)
                ?? throw new KeyNotFoundException("Claim not found.");

            if (claim.AssignedOfficerId != userId)
            {
                throw new UnauthorizedAccessException(
                    "You are not assigned to this claim.");
            }

            if (!dto.NewStatus.HasValue)
            {
                throw new InvalidOperationException(
                    "A new status is required.");
            }

            var newStatus = dto.NewStatus.Value;

            bool isValidTransition = claim.Status switch
            {
                ClaimStatus.UnderReview =>
                    newStatus == ClaimStatus.Approved ||
                    newStatus == ClaimStatus.Rejected,

                ClaimStatus.Approved =>
                    newStatus == ClaimStatus.Settled,

                _ => false
            };

            if (!isValidTransition)
            {
                throw new InvalidOperationException(
                    $"Cannot change status from {claim.Status} to {newStatus}.");
            }

            var previousStatus = claim.Status;

            claim.Status = newStatus;
            claim.UpdatedAt = DateTime.UtcNow;

            if (newStatus == ClaimStatus.Settled)
            {
                claim.SettlementAmount = claim.ClaimAmount;
            }

            _context.ClaimHistories.Add(new ClaimHistory
            {
                ClaimId = claim.Id,
                PreviousStatus = previousStatus,
                NewStatus = newStatus,
                ChangedByUserId = userId,
                Remarks = dto.Remarks,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return await MapClaimAsync(claim);
        }

        // Request additional information from a claimant
        public async Task<ClaimResponseDto> RequestInformationAsync(
            int claimId, RequestInformationDto dto, int userId)
        {
            var officer = await _context.Users.FindAsync(userId);

            if (officer == null ||
                officer.Role != UserRole.ClaimsOfficer)
            {
                throw new UnauthorizedAccessException(
                    "Only claims officers can request information.");
            }

            var claim = await _context.Claims.FindAsync(claimId)
                ?? throw new KeyNotFoundException("Claim not found.");

            if (claim.AssignedOfficerId != userId)
            {
                throw new UnauthorizedAccessException(
                    "You are not assigned to this claim.");
            }

            if (claim.Status != ClaimStatus.UnderReview)
            {
                throw new InvalidOperationException(
                    "The claim must be under review.");
            }

            var previousStatus = claim.Status;

            _context.InformationRequests.Add(new InformationRequest
            {
                ClaimId = claim.Id,
                RequestedByUserId = userId,
                RequestMessage = dto.RequestMessage,
                RequestedAt = DateTime.UtcNow,
                IsResolved = false
            });

            claim.Status = ClaimStatus.InformationRequired;
            claim.UpdatedAt = DateTime.UtcNow;

            _context.ClaimHistories.Add(new ClaimHistory
            {
                ClaimId = claim.Id,
                PreviousStatus = previousStatus,
                NewStatus = claim.Status,
                ChangedByUserId = userId,
                Remarks = dto.RequestMessage,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return await MapClaimAsync(claim);
        }

        // Allow a claimant to respond to an information request
        public async Task<ClaimResponseDto> RespondInformationAsync(
            int claimId, RespondInformationDto dto, int userId)
        {
            var claimant = await _context.Users.FindAsync(userId);

            if (claimant == null ||
                claimant.Role != UserRole.Claimant)
            {
                throw new UnauthorizedAccessException(
                    "Only claimants can respond to information requests.");
            }

            var claim = await _context.Claims.FindAsync(claimId)
                ?? throw new KeyNotFoundException("Claim not found.");

            if (claim.ClaimantId != userId)
            {
                throw new UnauthorizedAccessException(
                    "You do not own this claim.");
            }

            if (claim.Status != ClaimStatus.InformationRequired)
            {
                throw new InvalidOperationException(
                    "This claim is not awaiting information.");
            }

            var request = await _context.InformationRequests
                .Where(r => r.ClaimId == claimId && !r.IsResolved)
                .OrderByDescending(r => r.RequestedAt)
                .FirstOrDefaultAsync();

            if (request == null)
            {
                throw new InvalidOperationException(
                    "No pending information request found.");
            }

            request.ResponseMessage = dto.ResponseMessage;
            request.RespondedAt = DateTime.UtcNow;
            request.IsResolved = true;

            var previousStatus = claim.Status;

            claim.Status = ClaimStatus.UnderReview;
            claim.UpdatedAt = DateTime.UtcNow;

            _context.ClaimHistories.Add(new ClaimHistory
            {
                ClaimId = claim.Id,
                PreviousStatus = previousStatus,
                NewStatus = claim.Status,
                ChangedByUserId = userId,
                Remarks = dto.ResponseMessage,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return await MapClaimAsync(claim);
        }

        // Retrieve the activity history of a claim
        public async Task<List<ClaimHistory>> GetClaimHistoryAsync(
            int claimId, int userId)
        {
            var claim = await GetClaimByIdAsync(claimId, userId);

            if (claim == null)
            {
                throw new KeyNotFoundException("Claim not found.");
            }

            return await _context.ClaimHistories
                .AsNoTracking()
                .Where(h => h.ClaimId == claimId)
                .OrderBy(h => h.CreatedAt)
                .ToListAsync();
        }

        // Convert database model into response DTO
        private async Task<ClaimResponseDto> MapClaimAsync(
            Claim claim)
        {
            var claimant = await _context.Users
                .FindAsync(claim.ClaimantId);

            User? officer = null;

            if (claim.AssignedOfficerId.HasValue)
            {
                officer = await _context.Users
                    .FindAsync(claim.AssignedOfficerId.Value);
            }

            return new ClaimResponseDto
            {
                Id = claim.Id,
                ClaimNumber = claim.ClaimNumber,
                ClaimType = claim.ClaimType,
                Description = claim.Description,
                IncidentDate = claim.IncidentDate,
                ClaimAmount = claim.ClaimAmount,
                SettlementAmount = claim.SettlementAmount,
                Currency = claim.Currency,
                Status = claim.Status.ToString(),
                ClaimantId = claim.ClaimantId,
                ClaimantName = claimant?.FullName ?? string.Empty,
                AssignedOfficerId = claim.AssignedOfficerId,
                AssignedOfficerName = officer?.FullName,
                CreatedAt = claim.CreatedAt,
                UpdatedAt = claim.UpdatedAt
            };
        }
    }
}