using System.Text.Json.Serialization;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record EmployeeReviewItem
{
    /// <summary>
    /// Unique identifier for the review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>
    /// Review headline or summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    /// <summary>
    /// Pros described by the reviewer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pros")]
    public string? Pros { get; init; }

    /// <summary>
    /// Cons described by the reviewer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cons")]
    public string? Cons { get; init; }

    /// <summary>
    /// Overall star rating given by the reviewer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public int? Rating { get; init; }

    /// <summary>
    /// Link to the original review on the provider's site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("review_link")]
    public string? ReviewLink { get; init; }

    /// <summary>
    /// Job title of the reviewer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("job_title")]
    public string? JobTitle { get; init; }

    /// <summary>
    /// Publication date of the review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("review_date")]
    public string? ReviewDate { get; init; }

    /// <summary>
    /// Employment type of the reviewer. Example: REGULAR, CONTRACT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employment_status")]
    public string? EmploymentStatus { get; init; }

    /// <summary>
    /// True if the reviewer was a current employee at the time of writing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_current_employee")]
    public bool? IsCurrentEmployee { get; init; }

    /// <summary>
    /// Reviewer's tenure at the company in years.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("years_of_employment")]
    public int? YearsOfEmployment { get; init; }

    /// <summary>
    /// Location of the reviewer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// Country code of the reviewer's location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country_code")]
    public string? CountryCode { get; init; }

    /// <summary>
    /// Number of users who marked the review as helpful.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("helpful_count")]
    public int? HelpfulCount { get; init; }

    /// <summary>
    /// Number of users who marked the review as not helpful.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("not_helpful_count")]
    public int? NotHelpfulCount { get; init; }

    /// <summary>
    /// Reviewer's rating for career opportunities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("career_opportunities_rating")]
    public int? CareerOpportunitiesRating { get; init; }

    /// <summary>
    /// Reviewer's CEO sentiment. Example: APPROVE, DISAPPROVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ceo_rating")]
    public string? CeoRating { get; init; }

    /// <summary>
    /// Reviewer's rating for compensation and benefits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compensation_and_benefits_rating")]
    public int? CompensationAndBenefitsRating { get; init; }

    /// <summary>
    /// Reviewer's rating for culture and values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("culture_and_values_rating")]
    public int? CultureAndValuesRating { get; init; }

    /// <summary>
    /// Reviewer's rating for diversity and inclusion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("diversity_and_inclusion_rating")]
    public int? DiversityAndInclusionRating { get; init; }

    /// <summary>
    /// Reviewer's rating for senior management.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("senior_management_rating")]
    public int? SeniorManagementRating { get; init; }

    /// <summary>
    /// Reviewer's rating for work-life balance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("work_life_balance_rating")]
    public int? WorkLifeBalanceRating { get; init; }

    /// <summary>
    /// Language code of the review.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("language")]
    public string? Language { get; init; }

    /// <summary>
    /// Review provider identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
