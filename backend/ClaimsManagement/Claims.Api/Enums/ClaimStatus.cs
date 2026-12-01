namespace Claims.Api.Enums
{
    // defined the available claim statuses
    public enum ClaimStatus
    {
        Submitted = 0,
        UnderReview = 1,
        InformationRequired = 2,
        Approved = 3,
        Rejected = 4,
        Settled = 5
    }
}
