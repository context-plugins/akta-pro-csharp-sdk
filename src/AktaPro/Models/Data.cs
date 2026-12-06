using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record Data
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public string? Uuid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkedin_username")]
    public string? LinkedinUsername { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkedin_official_name")]
    public string? LinkedinOfficialName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_employees")]
    public int? TotalEmployees { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date")]
    public string? Date { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("growth_periods")]
    public IReadOnlyList<string>? GrowthPeriods { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headcount_growth")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? HeadcountGrowth
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headcount_by_function")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? HeadcountByFunction
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Data? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uuid.ValueEquals(other.Uuid)
            && LinkedinUsername.ValueEquals(other.LinkedinUsername)
            && LinkedinOfficialName.ValueEquals(other.LinkedinOfficialName)
            && TotalEmployees.ValueEquals(other.TotalEmployees)
            && Date.ValueEquals(other.Date)
            && GrowthPeriods.ValueEquals(other.GrowthPeriods)
            && HeadcountGrowth.ValueEquals(other.HeadcountGrowth)
            && HeadcountByFunction.ValueEquals(other.HeadcountByFunction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uuid);
        hash.AddValue(LinkedinUsername);
        hash.AddValue(LinkedinOfficialName);
        hash.AddValue(TotalEmployees);
        hash.AddValue(Date);
        hash.AddValue(GrowthPeriods);
        hash.AddValue(HeadcountGrowth);
        hash.AddValue(HeadcountByFunction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
