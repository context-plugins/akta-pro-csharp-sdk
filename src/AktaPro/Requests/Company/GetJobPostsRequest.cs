namespace AktaPro.Requests.Company;

/// <summary>
/// The inputs of the GetJobPosts operation.
/// </summary>
public sealed record GetJobPostsRequest
{
    /// <summary>
    /// Company website (e.g. 'canva.com') or a company UUID. The UUID can be obtained from the Company Search API.
    /// </summary>
    public required string Company { get; init; }

    /// <summary>
    /// Maximum number of job listings to return.
    /// </summary>
    public int Limit { get; init; } = 10;

    /// <summary>
    /// Number of listings to skip before returning records.
    /// </summary>
    public int Offset { get; init; } = 0;
}
