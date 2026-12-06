using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AktaPro.Core.Extensions;
using AktaPro.Core.Models;
using AktaPro.Core.Validation;
using AktaPro.Core.Validation.Attributes;
using AktaPro.Models.Enums;

namespace AktaPro.Models;

public record NewsArticle
{
    /// <summary>
    /// Headline of the article.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Canonical URL of the original article.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// Name of the publishing outlet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publisher")]
    public string? Publisher { get; init; }

    /// <summary>
    /// Publication date in YYYY-MM-DD format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("published_date")]
    public string? PublishedDate { get; init; }

    /// <summary>
    /// Article-level sentiment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment")]
    public Sentiment? Sentiment { get; init; }

    /// <summary>
    /// Relevance and quality score between 0.0 and 1.0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("news_score")]
    public double? NewsScore { get; init; }

    /// <summary>
    /// AI-generated summary of the article.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ai_summary")]
    public string? AiSummary { get; init; }

    /// <summary>
    /// Complete body text of the article.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("full_text")]
    public string? FullText { get; init; }

    /// <summary>
    /// ISO 639-1 language code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("original_language")]
    public string? OriginalLanguage { get; init; }

    /// <summary>
    /// Article author name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public string? Author { get; init; }

    /// <summary>
    /// Array of ISO 3166-1 alpha-2 country codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("countries")]
    public IReadOnlyList<string>? Countries { get; init; }

    /// <summary>
    /// Industries associated with the article.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industries")]
    public IReadOnlyList<Industry>? Industries { get; init; }

    /// <summary>
    /// News types associated with the article.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("types")]
    public IReadOnlyList<Tag>? Types { get; init; }

    /// <summary>
    /// Companies mentioned in the article.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_mentions")]
    public IReadOnlyList<CompanyMention>? CompanyMentions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NewsArticle? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Url.ValueEquals(other.Url)
            && Publisher.ValueEquals(other.Publisher)
            && PublishedDate.ValueEquals(other.PublishedDate)
            && Sentiment.ValueEquals(other.Sentiment)
            && NewsScore.ValueEquals(other.NewsScore)
            && AiSummary.ValueEquals(other.AiSummary)
            && FullText.ValueEquals(other.FullText)
            && OriginalLanguage.ValueEquals(other.OriginalLanguage)
            && Author.ValueEquals(other.Author)
            && Countries.ValueEquals(other.Countries)
            && Industries.ValueEquals(other.Industries)
            && Types.ValueEquals(other.Types)
            && CompanyMentions.ValueEquals(other.CompanyMentions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Url);
        hash.AddValue(Publisher);
        hash.AddValue(PublishedDate);
        hash.AddValue(Sentiment);
        hash.AddValue(NewsScore);
        hash.AddValue(AiSummary);
        hash.AddValue(FullText);
        hash.AddValue(OriginalLanguage);
        hash.AddValue(Author);
        hash.AddValue(Countries);
        hash.AddValue(Industries);
        hash.AddValue(Types);
        hash.AddValue(CompanyMentions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
