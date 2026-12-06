namespace AktaPro.Requests.Company;

/// <summary>
/// The inputs of the CompanySearch operation.
/// </summary>
public sealed record CompanySearchRequest
{
    /// <summary>
    /// A company name, website. The backend automatically resolves the input type. Examples: https://canva.com, canva
    /// </summary>
    public required string Query { get; init; }
}
