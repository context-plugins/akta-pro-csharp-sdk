using System;
using System.Text.Json.Serialization;
using AktaPro.Core.Enum;

namespace AktaPro.Models.Enums;

/// <summary>
/// Field to sort results by. Default: relevance
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortBy>))]
public sealed class SortBy : OpenStringEnum<SortBy>
{
    private SortBy(string value) : base(value)
    {
    }

    public static readonly SortBy Relevance = new("relevance");

    public static readonly SortBy RevenueEstimate = new("revenue_estimate");

    public static readonly SortBy ValuationEstimate = new("valuation_estimate");

    public static readonly SortBy EmployeeRange = new("employee_range");

    public static readonly SortBy TotalFunding = new("total_funding");

    public static readonly SortBy FoundedYear = new("founded_year");

    public TResult Match<TResult>(Func<TResult> onRelevance,
        Func<TResult> onRevenueEstimate,
        Func<TResult> onValuationEstimate,
        Func<TResult> onEmployeeRange,
        Func<TResult> onTotalFunding,
        Func<TResult> onFoundedYear,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Relevance => onRelevance(),
            _ when this == RevenueEstimate => onRevenueEstimate(),
            _ when this == ValuationEstimate => onValuationEstimate(),
            _ when this == EmployeeRange => onEmployeeRange(),
            _ when this == TotalFunding => onTotalFunding(),
            _ when this == FoundedYear => onFoundedYear(),
            _ => otherwise(Value)
        };

    public void Match(Action onRelevance,
        Action onRevenueEstimate,
        Action onValuationEstimate,
        Action onEmployeeRange,
        Action onTotalFunding,
        Action onFoundedYear,
        Action<string> otherwise)
    {
        if (this == Relevance) onRelevance();
        else if (this == RevenueEstimate) onRevenueEstimate();
        else if (this == ValuationEstimate) onValuationEstimate();
        else if (this == EmployeeRange) onEmployeeRange();
        else if (this == TotalFunding) onTotalFunding();
        else if (this == FoundedYear) onFoundedYear();
        else otherwise(Value);
    }
}
