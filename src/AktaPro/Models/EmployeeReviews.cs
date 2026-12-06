using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record EmployeeReviews
{
    /// <summary>
    /// Overall company rating per review provider. Keys are provider identifiers (e.g. glassdoor), values are floats.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overall_rating")]
    public IReadOnlyDictionary<string, JsonElement>? OverallRating
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Dimension-level ratings broken out per provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("other_ratings")]
    public IReadOnlyList<OtherRating>? OtherRatings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reviews")]
    public Reviews? Reviews { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EmployeeReviews? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OverallRating.ValueEquals(other.OverallRating)
            && OtherRatings.ValueEquals(other.OtherRatings)
            && Reviews.ValueEquals(other.Reviews)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OverallRating);
        hash.AddValue(OtherRatings);
        hash.AddValue(Reviews);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
