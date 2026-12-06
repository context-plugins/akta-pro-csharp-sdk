using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AktaPro.Core;
using AktaPro.Core.Exceptions;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;
using AktaPro.Core.Request;
using AktaPro.Core.Response;
using AktaPro.Errors;
using AktaPro.Models;
using AktaPro.Requests.News;

namespace AktaPro.Api;

/// <summary>
/// Enriched news articles with AI summaries, sentiment, and company mentions
/// </summary>
public sealed class News
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal News(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1NewsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch enriched news articles for a company or industry. Each article includes AI-generated summary, full text, sentiment, event tags, industry classifications, and resolved company mentions.
    /// Results are returned synchronously — no polling required.
    /// </remarks>
    public Task<V1NewsResponse> GetNews(GetNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/news"),
            [],
            [
                new Param("company", request.Company),
                new Param("primary_company", request.PrimaryCompany),
                new Param("industry", request.Industry),
                new Param("query", request.Query),
                new Param("title", request.Title),
                new Param("start_date", request.StartDate?.ToDate()),
                new Param("end_date", request.EndDate?.ToDate()),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("group_articles", request.GroupArticles),
                new Param("news_score_list", request.NewsScoreList),
                new Param("countries", request.Countries),
                new Param("blacklisted", request.Blacklisted),
                new Param("type_list", request.TypeList),
                new Param("sentiment_list", request.SentimentList),
                new Param("entity_person_list", request.EntityPersonList),
                new Param("entity_location_list", request.EntityLocationList),
                new Param("entity_product_list", request.EntityProductList),
                new Param("entity_event_list", request.EntityEventList),
                new Param("naics_code_list", request.NaicsCodeList),
                new Param("sic_code_list", request.SicCodeList),
                new Param("iptc_code_list", request.IptcCodeList),
                new Param("iab_code_list", request.IabCodeList),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1NewsResponse>(),
            GetNewsError.Response,
            _auth.XApiKeyAuth,
            requestOptions,
            cancellationToken);
}
