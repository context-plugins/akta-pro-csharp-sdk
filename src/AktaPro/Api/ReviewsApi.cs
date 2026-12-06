using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AktaPro.Core;
using AktaPro.Core.Exceptions;
using AktaPro.Core.Models;
using AktaPro.Core.Request;
using AktaPro.Core.Response;
using AktaPro.Errors;
using AktaPro.Models;
using AktaPro.Requests.ReviewsApi;

namespace AktaPro.Api;

/// <summary>
/// Product and employee reviews from external sources
/// </summary>
public sealed class ReviewsApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ReviewsApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Employee Reviews
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1CompanyEmployeeReviewsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEmployeeReviewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a company's employee review data including overall ratings, dimension-level ratings (culture, work-life balance, senior management and more) and individual employee reviews.
    /// Results are returned in the API response.
    /// </remarks>
    public Task<V1CompanyEmployeeReviewsResponse> GetEmployeeReviews(GetEmployeeReviewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/employee-reviews"),
            [],
            [
                new Param("company", request.Company),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1CompanyEmployeeReviewsResponse>(),
            GetEmployeeReviewsError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Product Reviews
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1CompanyProductReviewsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProductReviewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches a company's product catalog and detailed reviews per product including ratings, star distribution, pros, cons, pricing and individual review content.
    /// Results are returned in the API response.
    /// </remarks>
    public Task<V1CompanyProductReviewsResponse> GetProductReviews(GetProductReviewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/product-reviews"),
            [],
            [
                new Param("company", request.Company),
                new Param("products", request.Products),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1CompanyProductReviewsResponse>(),
            GetProductReviewsError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);
}
