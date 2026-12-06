using AktaPro.Models;

namespace AktaPro.Requests.ListGeneration;

/// <summary>
/// The inputs of the TranslateQuery operation.
/// </summary>
public sealed record TranslateQueryOperationRequest
{
    public required TranslateQueryRequest Body { get; init; }
}
