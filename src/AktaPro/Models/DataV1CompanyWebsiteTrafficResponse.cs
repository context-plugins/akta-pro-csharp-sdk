using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record DataV1CompanyWebsiteTrafficResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public string? Uuid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engagements")]
    public IReadOnlyDictionary<string, JsonElement>? Engagements
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimated_monthly_visits")]
    public IReadOnlyDictionary<string, JsonElement>? EstimatedMonthlyVisits
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traffic_sources")]
    public IReadOnlyDictionary<string, JsonElement>? TrafficSources
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataV1CompanyWebsiteTrafficResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uuid.ValueEquals(other.Uuid)
            && Engagements.ValueEquals(other.Engagements)
            && EstimatedMonthlyVisits.ValueEquals(other.EstimatedMonthlyVisits)
            && TrafficSources.ValueEquals(other.TrafficSources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uuid);
        hash.AddValue(Engagements);
        hash.AddValue(EstimatedMonthlyVisits);
        hash.AddValue(TrafficSources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
