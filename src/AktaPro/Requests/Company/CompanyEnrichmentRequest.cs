namespace AktaPro.Requests.Company;

/// <summary>
/// The inputs of the CompanyEnrichment operation.
/// </summary>
public sealed record CompanyEnrichmentRequest
{
    /// <summary>
    /// Company website (e.g. 'https://canva.com') or a company UUID (e.g. '00031n-tesla'). The UUID can be obtained from the Company Search API.
    /// </summary>
    public required string Company { get; init; }

    /// <summary>
    /// Comma-separated list of sections to return. Copy-paste example: <c>firmographic,business_model,company_assessment,trust_signal,company_hierarchy,digital_presence,financial_estimate,location,management_profile,product_offering,strategic_signal,customer_profile,industry,technology,funding_detail,mna_and_investment</c>. Note: <c>funding_detail</c> and <c>mna_and_investment</c> are available on the subscription and Enterprise tier only.
    /// </summary>
    public string? Sections { get; init; }
}
