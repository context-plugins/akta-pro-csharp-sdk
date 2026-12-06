using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record DataAktaProReviewsApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public string? Uuid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_reviews")]
    public IReadOnlyList<ProductReview>? ProductReviews { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAktaProReviewsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uuid.ValueEquals(other.Uuid)
            && ProductReviews.ValueEquals(other.ProductReviews)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uuid);
        hash.AddValue(ProductReviews);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
