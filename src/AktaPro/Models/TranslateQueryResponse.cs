using System.Text.Json.Serialization;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record TranslateQueryResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public DataAktaProListGenerationApi? Data { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credits_consumed")]
    public double? CreditsConsumed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
