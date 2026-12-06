using System;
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
using AktaPro.Requests.Company;

namespace AktaPro.Api;

/// <summary>
/// Company data enrichment, search, and addition
/// </summary>
public sealed class Company
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Company(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Company Enrichment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1CompanyEnrichmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompanyEnrichmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve structured company data — firmographics, funding, headcount, web traffic, business model, and financials.
    /// Specify which sections you need; only requested sections are returned.
    /// </remarks>
    public Task<V1CompanyEnrichmentResponse> CompanyEnrichment(CompanyEnrichmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/enrichment"),
            [],
            [new Param("company", request.Company), new Param("sections", request.Sections)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1CompanyEnrichmentResponse>(),
            CompanyEnrichmentError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Company Search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1CompanySearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompanySearchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Resolve a company name, website domain, or UUID into a structured company record.
    /// This is a free endpoint — it does not consume API credits.
    /// </remarks>
    public Task<V1CompanySearchResponse> CompanySearch(CompanySearchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/search"),
            [],
            [new Param("query", request.Query)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1CompanySearchResponse>(),
            CompanySearchError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Company Addition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1CompanyAdditionRequestsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCompanyAdditionRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submits a company that is not yet in akta.pro's database to be added, returning a request ID to track, or the existing company if it is already present.
    /// This is a free endpoint — it does not consume API credits.
    /// </remarks>
    public Task<V1CompanyAdditionRequestsResponse> CreateCompanyAdditionRequest(CreateCompanyAdditionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/addition-requests"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V1CompanyAdditionRequestsResponse>(),
            CreateCompanyAdditionRequestError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Headcount Trends
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1CompanyHeadcountTrendsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHeadcountTrendsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches a company's LinkedIn-sourced headcount data, including total employee count, historical growth trends, and a functional breakdown of the workforce.
    /// </remarks>
    public Task<V1CompanyHeadcountTrendsResponse> GetHeadcountTrends(GetHeadcountTrendsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/headcount-trends"),
            [],
            [new Param("company", request.Company)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1CompanyHeadcountTrendsResponse>(),
            GetHeadcountTrendsError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Job Posts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1CompanyJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetJobPostsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches live LinkedIn and Indeed job listings for a company, including title, location, description, compensation, experience level, and extracted key skills.
    /// </remarks>
    public Task<V1CompanyJobsResponse> GetJobPosts(GetJobPostsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/jobs"),
            [],
            [
                new Param("company", request.Company),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1CompanyJobsResponse>(),
            GetJobPostsError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Social Posts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1CompanyPostsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSocialPostsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches social media posts published by a company, including content type, text, publish date, paid/repost flags, an AI classification, and detailed engagement metrics.
    /// </remarks>
    public Task<V1CompanyPostsResponse> GetSocialPosts(GetSocialPostsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/posts"),
            [],
            [
                new Param("company", request.Company),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1CompanyPostsResponse>(),
            GetSocialPostsError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Website Traffic
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1CompanyWebsiteTrafficResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWebsiteTrafficError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches a company's website traffic signals, including engagement metrics, historical monthly visit estimates, and a breakdown of traffic by acquisition source.
    /// </remarks>
    public Task<V1CompanyWebsiteTrafficResponse> GetWebsiteTraffic(GetWebsiteTrafficRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/website-traffic"),
            [],
            [new Param("company", request.Company)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1CompanyWebsiteTrafficResponse>(),
            GetWebsiteTrafficError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Industry Search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1IndustrySearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="IndustrySearchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Resolves an industry from a free-text query and returns matching industry codes ranked by similarity.
    /// This is a free endpoint — it does not consume API credits.
    /// </remarks>
    public Task<V1IndustrySearchResponse> IndustrySearch(IndustrySearchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/industry/search"),
            [],
            [new Param("query", request.Query), new Param("level", request.Level)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1IndustrySearchResponse>(),
            IndustrySearchError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);
}
