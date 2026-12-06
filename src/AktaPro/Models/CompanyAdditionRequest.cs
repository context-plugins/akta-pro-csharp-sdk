using System;
using System.Text.Json.Serialization;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record CompanyAdditionRequest
{
    /// <summary>
    /// Name of the company to add. Example: solios
    /// </summary>
    [JsonPropertyName("company_name")]
    public required string CompanyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Primary website URL of the company. Used to disambiguate and resolve the company. Example: https://www.soleosenergy.com/
    /// </summary>
    [JsonPropertyName("website")]
    public required string Website
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
