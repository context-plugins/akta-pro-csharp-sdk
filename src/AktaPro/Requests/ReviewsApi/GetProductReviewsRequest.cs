using System.Collections.Generic;
using AktaPro.Core.Validation.Attributes;

namespace AktaPro.Requests.ReviewsApi;

/// <summary>
/// The inputs of the GetProductReviews operation.
/// </summary>
public sealed record GetProductReviewsRequest
{
    /// <summary>
    /// Company website (e.g. 'canva.com') or a company UUID. The UUID can be obtained from the Company Search API.
    /// </summary>
    public required string Company { get; init; }

    /// <summary>
    /// List of product_id values to fetch reviews for. Pass the parameter multiple times to request more than one product. If omitted, the response returns the product list only.
    /// </summary>
    public IReadOnlyList<string>? Products { get; init; }

    /// <summary>
    /// Maximum number of reviews to return per product. Only applies when products is provided.
    /// </summary>
    [Maximum(50)]
    public int Limit { get; init; } = 0;

    /// <summary>
    /// Number of reviews to skip before returning records. Use with limit for pagination.
    /// </summary>
    public int Offset { get; init; } = 0;
}
