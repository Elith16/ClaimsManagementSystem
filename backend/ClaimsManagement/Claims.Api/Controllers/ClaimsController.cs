using Claims.Api.DTOs;
using Claims.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Claims.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimsController : ControllerBase
    {
        private readonly ClaimService _claimService;
        private readonly IWebHostEnvironment _environment;

        public ClaimsController(
            ClaimService claimService,
            IWebHostEnvironment environment)
        {
            _claimService = claimService;
            _environment = environment;
        }

        // POST: api/claims
        [HttpPost]
        public async Task<IActionResult> CreateClaim(
            [FromBody] CreateClaimDto dto,
            [FromHeader(Name = "X-User-Id")] int userId)
        {
            if (!_environment.IsDevelopment())
            {
                return StatusCode(403);
            }

            if (userId <= 0)
            {
                return BadRequest(new
                {
                    message = "A valid user ID is required."
                });
            }

            try
            {
                var claim = await _claimService
                    .CreateClaimAsync(dto, userId);

                return StatusCode(201, claim);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // GET: api/claims
        [HttpGet]
        public async Task<IActionResult> GetClaims(
            [FromHeader(Name = "X-User-Id")] int userId)
        {
            if (!_environment.IsDevelopment())
            {
                return StatusCode(403);
            }

            if (userId <= 0)
            {
                return BadRequest(new
                {
                    message = "A valid user ID is required."
                });
            }

            try
            {
                var claims = await _claimService
                    .GetClaimsAsync(userId);

                return Ok(claims);
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(403, new
                {
                    message = "You are not authorized to view claims."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // GET: api/claims/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetClaimById(
            int id,
            [FromHeader(Name = "X-User-Id")] int userId)
        {
            if (!_environment.IsDevelopment())
            {
                return StatusCode(403);
            }

            if (userId <= 0)
            {
                return BadRequest(new
                {
                    message = "A valid user ID is required."
                });
            }

            try
            {
                var claim = await _claimService
                    .GetClaimByIdAsync(id, userId);

                if (claim == null)
                {
                    return NotFound(new
                    {
                        message = "Claim not found."
                    });
                }

                return Ok(claim);
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(403, new
                {
                    message = "You are not authorized to view this claim."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/claims/{id}/assign
        [HttpPut("{id:int}/assign")]
        public async Task<IActionResult> AssignClaim(
            int id,
            [FromBody] AssignClaimDto dto,
            [FromHeader(Name = "X-User-Id")] int userId)
        {
            if (!_environment.IsDevelopment())
            {
                return StatusCode(403);
            }

            if (userId <= 0)
            {
                return BadRequest(new
                {
                    message = "A valid user ID is required."
                });
            }

            try
            {
                var claim = await _claimService
                    .AssignClaimAsync(id, dto, userId);

                return Ok(claim);
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(403, new
                {
                    message = "You are not authorized to assign claims."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/claims/{id}/status
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateClaimStatus(
            int id,
            [FromBody] UpdateClaimStatusDto dto,
            [FromHeader(Name = "X-User-Id")] int userId)
        {
            if (!_environment.IsDevelopment())
            {
                return StatusCode(403);
            }

            if (userId <= 0)
            {
                return BadRequest(new
                {
                    message = "A valid user ID is required."
                });
            }

            try
            {
                var claim = await _claimService
                    .UpdateClaimStatusAsync(id, dto, userId);

                return Ok(claim);
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(403, new
                {
                    message = "You are not authorized to update claim status."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/claims/{id}/request-information
        [HttpPost("{id:int}/request-information")]
        public async Task<IActionResult> RequestInformation(
            int id,
            [FromBody] RequestInformationDto dto,
            [FromHeader(Name = "X-User-Id")] int userId)
        {
            if (!_environment.IsDevelopment())
            {
                return StatusCode(403);
            }

            if (userId <= 0)
            {
                return BadRequest(new
                {
                    message = "A valid user ID is required."
                });
            }

            try
            {
                var claim = await _claimService
                    .RequestInformationAsync(id, dto, userId);

                return Ok(claim);
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(403, new
                {
                    message = "You are not authorized to request information."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/claims/{id}/respond-information
        [HttpPost("{id:int}/respond-information")]
        public async Task<IActionResult> RespondInformation(
            int id,
            [FromBody] RespondInformationDto dto,
            [FromHeader(Name = "X-User-Id")] int userId)
        {
            if (!_environment.IsDevelopment())
            {
                return StatusCode(403);
            }

            if (userId <= 0)
            {
                return BadRequest(new
                {
                    message = "A valid user ID is required."
                });
            }

            try
            {
                var claim = await _claimService
                    .RespondInformationAsync(id, dto, userId);

                return Ok(claim);
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(403, new
                {
                    message = "You are not authorized to respond to this information request."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // GET: api/claims/{id}/history
        [HttpGet("{id:int}/history")]
        public async Task<IActionResult> GetClaimHistory(
            int id,
            [FromHeader(Name = "X-User-Id")] int userId)
        {
            if (!_environment.IsDevelopment())
            {
                return StatusCode(403);
            }

            if (userId <= 0)
            {
                return BadRequest(new
                {
                    message = "A valid user ID is required."
                });
            }

            try
            {
                var history = await _claimService
                    .GetClaimHistoryAsync(id, userId);

                return Ok(history);
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(403, new
                {
                    message = "You are not authorized to view this claim history."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}