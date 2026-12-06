using AktaPro.Models;

namespace AktaPro.Requests.Company;

/// <summary>
/// The inputs of the CreateCompanyAdditionRequest operation.
/// </summary>
public sealed record CreateCompanyAdditionRequest
{
    /// <summary>
    /// Company addition request
    /// </summary>
    public required CompanyAdditionRequest Body { get; init; }
}
