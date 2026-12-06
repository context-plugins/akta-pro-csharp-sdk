using System.Text.Json.Serialization;
using AktaPro.Core.Models;

namespace AktaPro.Models;

public record EmployeeReview
{
    /// <summary>
    /// Company UUID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public string? Uuid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employee_reviews")]
    public EmployeeReviews? EmployeeReviews { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
