using System;
using System.Text.Json.Serialization;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record TranslateQueryRequest
{
    /// <summary>
    /// Natural language description of target companies (e.g. 'series a companies in mumbai working in climate tech').
    /// </summary>
    [JsonPropertyName("query")]
    public required string Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
