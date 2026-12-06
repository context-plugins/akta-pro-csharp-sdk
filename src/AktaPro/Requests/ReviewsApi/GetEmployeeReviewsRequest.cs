using AktaPro.Core.Validation.Attributes;

namespace AktaPro.Requests.ReviewsApi;

/// <summary>
/// The inputs of the GetEmployeeReviews operation.
/// </summary>
public sealed record GetEmployeeReviewsRequest
{
    /// <summary>
    /// Company website (e.g. 'canva.com') or a company UUID. The UUID can be obtained from the Company Search API.
    /// </summary>
    public required string Company { get; init; }

    /// <summary>
    /// Maximum number of reviews to return.
    /// </summary>
    [Maximum(100)]
    public int Limit { get; init; } = 10;

    /// <summary>
    /// Number of reviews to skip before returning records. Use with limit for pagination.
    /// </summary>
    public int Offset { get; init; } = 0;
}
