using System;
using System.Text.Json.Serialization;
using AktaPro.Core.Enum;

namespace AktaPro.Models.Enums;

/// <summary>
/// Public market status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompanyStatus>))]
public sealed class CompanyStatus : OpenStringEnum<CompanyStatus>
{
    private CompanyStatus(string value) : base(value)
    {
    }

    public static readonly CompanyStatus Public = new("public");

    public static readonly CompanyStatus Private = new("private");

    public static readonly CompanyStatus Acquired = new("acquired");

    public static readonly CompanyStatus Delisted = new("delisted");

    public static readonly CompanyStatus Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onPublic,
        Func<TResult> onPrivate,
        Func<TResult> onAcquired,
        Func<TResult> onDelisted,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Private => onPrivate(),
            _ when this == Acquired => onAcquired(),
            _ when this == Delisted => onDelisted(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic,
        Action onPrivate,
        Action onAcquired,
        Action onDelisted,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Private) onPrivate();
        else if (this == Acquired) onAcquired();
        else if (this == Delisted) onDelisted();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
