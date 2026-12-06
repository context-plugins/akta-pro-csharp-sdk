using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;
using AktaPro.Models.Enums;

namespace AktaPro.Models;

public record ListGenerationRequest
{
    /// <summary>
    /// Natural language search query (e.g. 'SaaS companies in the US with Series A funding'). Cannot be used with filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("query")]
    public string? Query { get; init; }

    /// <summary>
    /// Structured filter conditions. Use the Filter Builder API to generate valid filters. Cannot be used with query. See filter options at /api-reference/listgen-api.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public IReadOnlyDictionary<string, JsonElement>? Filters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Data enrichment sections to include. Values: firmographic, business_model, company_assessment, trust_signal, company_hierarchy, digital_presence, financial_estimate, location, management_profile, product_offering, strategic_signal, customer_profile, industry, technology, funding_detail (Subscription, Enterprise), mna_and_investment (Subscription, Enterprise)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sections")]
    public IReadOnlyList<string>? Sections { get; init; }

    /// <summary>
    /// Field to sort results by. Default: relevance
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sort_by")]
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// Sort direction. Default: desc
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sort_order")]
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// Maximum companies to return. Default: 50, Max: 500
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// Number of results to skip for pagination. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offset")]
    public int? Offset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListGenerationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Query.ValueEquals(other.Query)
            && Filters.ValueEquals(other.Filters)
            && Sections.ValueEquals(other.Sections)
            && SortBy.ValueEquals(other.SortBy)
            && SortOrder.ValueEquals(other.SortOrder)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Query);
        hash.AddValue(Filters);
        hash.AddValue(Sections);
        hash.AddValue(SortBy);
        hash.AddValue(SortOrder);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
