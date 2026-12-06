namespace AktaPro.Requests.Company;

/// <summary>
/// The inputs of the IndustrySearch operation.
/// </summary>
public sealed record IndustrySearchRequest
{
    /// <summary>
    /// Free-text industry name or topic to search for. Example: 'warehouse automation'
    /// </summary>
    public required string Query { get; init; }

    /// <summary>
    /// Restrict results to one or more levels of the industry taxonomy hierarchy. Accepts a single level or a comma-separated list of multiple levels. Available values: l1, l2, l3, l4, all. Default is l4.
    /// </summary>
    public string? Level { get; init; }
}
