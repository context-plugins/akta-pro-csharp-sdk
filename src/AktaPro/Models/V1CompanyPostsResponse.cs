using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record V1CompanyPostsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public IReadOnlyDictionary<string, JsonElement>? Data
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offset")]
    public int? Offset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credits_consumed")]
    public double? CreditsConsumed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1CompanyPostsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Data.ValueEquals(other.Data)
            && Count.ValueEquals(other.Count)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && CreditsConsumed.ValueEquals(other.CreditsConsumed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Data);
        hash.AddValue(Count);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(CreditsConsumed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
