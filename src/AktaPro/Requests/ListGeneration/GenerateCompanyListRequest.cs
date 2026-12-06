using AktaPro.Models;

namespace AktaPro.Requests.ListGeneration;

/// <summary>
/// The inputs of the GenerateCompanyList operation.
/// </summary>
public sealed record GenerateCompanyListRequest
{
    public required ListGenerationRequest Body { get; init; }
}
