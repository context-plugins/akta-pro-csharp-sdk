using System.Net.Http;
using AktaPro.Api;
using AktaPro.Core;
using AktaPro.Core.Configuration;
using AktaPro.Core.Logging;
using AktaPro.Core.Models;

namespace AktaPro;

/// <summary>
/// Akta provides APIs for company intelligence and news monitoring:
/// <para>
/// 1.
/// </para>
/// </summary>
public sealed class AktaProClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AktaProClient(HttpClient httpClient, AktaProClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AktaProClient/1.0.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AKTA_PRO_LOG"),
            "AktaProClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    /// <summary>
    /// Company data enrichment, search, and addition
    /// </summary>
    public Company Company => field ??= new Company(_rawClient, _server, _auth);

    /// <summary>
    /// Build targeted company lists using structured filters or natural language queries
    /// </summary>
    public ListGeneration ListGeneration => field ??= new ListGeneration(_rawClient, _server, _auth);

    /// <summary>
    /// Enriched news articles with AI summaries, sentiment, and company mentions
    /// </summary>
    public News News => field ??= new News(_rawClient, _server, _auth);

    /// <summary>
    /// Product and employee reviews from external sources
    /// </summary>
    public ReviewsApi ReviewsApi => field ??= new ReviewsApi(_rawClient, _server, _auth);

    /// <summary>
    /// Utility endpoints for request tracking
    /// </summary>
    public SupportingApIs SupportingApIs => field ??= new SupportingApIs(_rawClient, _server, _auth);
}
