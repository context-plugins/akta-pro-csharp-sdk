using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AktaPro.Core;
using AktaPro.Core.ErrorResponse;
using AktaPro.Core.Exceptions;
using AktaPro.Core.Models;
using AktaPro.Core.Request;
using AktaPro.Core.Response;
using AktaPro.Errors;
using AktaPro.Models;
using AktaPro.Requests.ListGeneration;

namespace AktaPro.Api;

/// <summary>
/// Build targeted company lists using structured filters or natural language queries
/// </summary>
public sealed class ListGeneration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ListGeneration(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Generate company list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGenerationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GenerateCompanyListError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Build targeted company lists using structured filters or natural language queries, with optional data enrichment.
    /// </remarks>
    public Task<ListGenerationResponse> GenerateCompanyList(GenerateCompanyListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/list/generate/companies/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListGenerationResponse>(),
            GenerateCompanyListError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Translate query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TranslateQueryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Converts natural language queries into structured filter conditions for the List Generation API.
    /// </remarks>
    public Task<TranslateQueryResponse> TranslateQuery(TranslateQueryOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/list/filter-builder/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TranslateQueryResponse>(),
            RawErrorResponse.Instance,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);
}
