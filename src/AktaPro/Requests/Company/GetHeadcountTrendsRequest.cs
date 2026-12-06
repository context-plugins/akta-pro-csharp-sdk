namespace AktaPro.Requests.Company;

/// <summary>
/// The inputs of the GetHeadcountTrends operation.
/// </summary>
public sealed record GetHeadcountTrendsRequest
{
    /// <summary>
    /// Company website (e.g. 'canva.com') or a company UUID. The UUID can be obtained from the Company Search API.
    /// </summary>
    public required string Company { get; init; }
}
