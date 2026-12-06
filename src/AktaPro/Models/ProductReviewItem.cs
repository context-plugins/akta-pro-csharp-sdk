using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record ProductReviewItem
{
    /// <summary>
    /// Unique identifier for the review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("review_id")]
    public int? ReviewId { get; init; }

    /// <summary>
    /// Title of the review as submitted by the reviewer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("review_title")]
    public string? ReviewTitle { get; init; }

    /// <summary>
    /// Full text of the review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("review_content")]
    public string? ReviewContent { get; init; }

    /// <summary>
    /// Structured question-and-answer pairs from the review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("review_question_answers")]
    public IReadOnlyList<ReviewQuestionAnswer>? ReviewQuestionAnswers { get; init; }

    /// <summary>
    /// Rating given by the reviewer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("review_rating")]
    public double? ReviewRating { get; init; }

    /// <summary>
    /// Publication date of the review in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publish_date")]
    public string? PublishDate { get; init; }

    /// <summary>
    /// Reviewer's company size band.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reviewer_company_size")]
    public string? ReviewerCompanySize { get; init; }

    /// <summary>
    /// Link to the original review on the provider's site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("review_link")]
    public string? ReviewLink { get; init; }

    /// <summary>
    /// Review provider identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProductReviewItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReviewId.ValueEquals(other.ReviewId)
            && ReviewTitle.ValueEquals(other.ReviewTitle)
            && ReviewContent.ValueEquals(other.ReviewContent)
            && ReviewQuestionAnswers.ValueEquals(other.ReviewQuestionAnswers)
            && ReviewRating.ValueEquals(other.ReviewRating)
            && PublishDate.ValueEquals(other.PublishDate)
            && ReviewerCompanySize.ValueEquals(other.ReviewerCompanySize)
            && ReviewLink.ValueEquals(other.ReviewLink)
            && Provider.ValueEquals(other.Provider)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReviewId);
        hash.AddValue(ReviewTitle);
        hash.AddValue(ReviewContent);
        hash.AddValue(ReviewQuestionAnswers);
        hash.AddValue(ReviewRating);
        hash.AddValue(PublishDate);
        hash.AddValue(ReviewerCompanySize);
        hash.AddValue(ReviewLink);
        hash.AddValue(Provider);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
