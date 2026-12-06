using System;
using AktaPro.Core.Validation.Attributes;
using AktaPro.Models.Enums;

namespace AktaPro.Requests.News;

/// <summary>
/// The inputs of the GetNews operation.
/// </summary>
public sealed record GetNewsRequest
{
    /// <summary>
    /// Website (e.g. 'https://canva.com') or company UUID returned by the Company Search API.
    /// </summary>
    public string? Company { get; init; }

    /// <summary>
    /// Filter to return only articles where the specified company is the primary company featured. Cannot be used with the <c>company</c> parameter.
    /// </summary>
    public string? PrimaryCompany { get; init; }

    /// <summary>
    /// Comma separated list of industry codes to filter articles by. Use industry search endpoint to fetch the list of industry codes for a given industry topic.
    /// </summary>
    public string? Industry { get; init; }

    /// <summary>
    /// Topic name to search articles. Allows open-ended topic name. Eg. Crude oil price developments
    /// </summary>
    public string? Query { get; init; }

    /// <summary>
    /// Searches articles based on the title entered.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Start of the date range, formatted as YYYY-MM-DD. Non-enterprise plans are limited to a 6-month lookback.
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// End of the date range, formatted as YYYY-MM-DD. Default = today.
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Maximum number of news articles to return. Default = 10, Max = 100.
    /// </summary>
    [Maximum(100)]
    public int Limit { get; init; } = 10;

    /// <summary>
    /// Number of results to skip before returning records. Use with limit for pagination.
    /// </summary>
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Accepts boolean. True will group similar articles from the same event.
    /// </summary>
    public bool? GroupArticles { get; init; }

    /// <summary>
    /// Filter by news score tier. Accepted values: High, Medium, Low, all. Default = all
    /// </summary>
    public NewsScoreList? NewsScoreList { get; init; }

    /// <summary>
    /// Filters articles based on the country of the event. Comma separated list of ISO country codes.
    /// </summary>
    public string? Countries { get; init; }

    /// <summary>
    /// Comma separated list of publisher domains to exclude.
    /// </summary>
    public string? Blacklisted { get; init; }

    /// <summary>
    /// Filter by news type. Download full list from https://playground.akta.pro/news-tags.csv. Default = all.
    /// </summary>
    public string? TypeList { get; init; }

    /// <summary>
    /// Comma-separated list of sentiments to filter by. Accepted values: positive, negative, neutral, all. Default = all. Example: sentiment_list=positive,negative
    /// </summary>
    public string? SentimentList { get; init; }

    /// <summary>
    /// Comma separated list of people names.
    /// </summary>
    public string? EntityPersonList { get; init; }

    /// <summary>
    /// Comma separated list of locations.
    /// </summary>
    public string? EntityLocationList { get; init; }

    /// <summary>
    /// Comma separated list of product names.
    /// </summary>
    public string? EntityProductList { get; init; }

    /// <summary>
    /// Comma separated list of event names.
    /// </summary>
    public string? EntityEventList { get; init; }

    /// <summary>
    /// Comma separated list of NAICS codes.
    /// </summary>
    public string? NaicsCodeList { get; init; }

    /// <summary>
    /// Comma separated list of SIC codes.
    /// </summary>
    public string? SicCodeList { get; init; }

    /// <summary>
    /// Comma separated list of IPTC codes.
    /// </summary>
    public string? IptcCodeList { get; init; }

    /// <summary>
    /// Comma separated list of IAB codes.
    /// </summary>
    public string? IabCodeList { get; init; }
}
