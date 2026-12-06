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
using AktaPro.Requests.SupportingApIs;

namespace AktaPro.Api;

/// <summary>
/// Utility endpoints for request tracking
/// </summary>
public sealed class SupportingApIs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SupportingApIs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Request Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1StatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRequestStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the current status of an asynchronous request, such as a company addition request, by its request ID.
    /// This is a free endpoint — it does not consume API credits.
    /// </remarks>
    public Task<V1StatusResponse> GetRequestStatus(GetRequestStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/status/{request_id}"),
            [new TemplateParam("request_id", request.RequestId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1StatusResponse>(),
            GetRequestStatusError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);
}
