using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record ProductReview
{
    /// <summary>
    /// Unique identifier for the product. Use this value in the products query parameter to fetch reviews.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Display name of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_name")]
    public string? ProductName { get; init; }

    /// <summary>
    /// Primary category of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("main_category")]
    public string? MainCategory { get; init; }

    /// <summary>
    /// All categories the product belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categories")]
    public IReadOnlyList<string>? Categories { get; init; }

    /// <summary>
    /// Description of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Average rating per review provider. Keys are provider identifiers (e.g. g2) and values are floats. Present only when products is provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public IReadOnlyDictionary<string, JsonElement>? Rating
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Distribution of star ratings per review provider. Keys are provider identifiers (e.g. g2), values are objects keyed by star value (1 through 5) with integer counts. Present only when products is provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("star_distribution")]
    public IReadOnlyDictionary<string, JsonElement>? StarDistribution
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Aggregated pros mentioned across reviews. Present only when products is provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pros_list")]
    public IReadOnlyList<string>? ProsList { get; init; }

    /// <summary>
    /// Aggregated cons mentioned across reviews. Present only when products is provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cons_list")]
    public IReadOnlyList<string>? ConsList { get; init; }

    /// <summary>
    /// Pricing information for the product. Present only when products is provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pricing")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Pricing
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    /// <summary>
    /// Reviews container. Present only when products is provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reviews")]
    public ReviewsProductReview? Reviews { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProductReview? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ProductName.ValueEquals(other.ProductName)
            && MainCategory.ValueEquals(other.MainCategory)
            && Categories.ValueEquals(other.Categories)
            && Description.ValueEquals(other.Description)
            && Rating.ValueEquals(other.Rating)
            && StarDistribution.ValueEquals(other.StarDistribution)
            && ProsList.ValueEquals(other.ProsList)
            && ConsList.ValueEquals(other.ConsList)
            && Pricing.ValueEquals(other.Pricing)
            && Reviews.ValueEquals(other.Reviews)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ProductName);
        hash.AddValue(MainCategory);
        hash.AddValue(Categories);
        hash.AddValue(Description);
        hash.AddValue(Rating);
        hash.AddValue(StarDistribution);
        hash.AddValue(ProsList);
        hash.AddValue(ConsList);
        hash.AddValue(Pricing);
        hash.AddValue(Reviews);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
