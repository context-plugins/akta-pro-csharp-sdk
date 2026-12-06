using System;
using System.Text.Json.Serialization;
using AktaPro.Core.Enum;

namespace AktaPro.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<NewsScoreList>))]
public sealed class NewsScoreList : OpenStringEnum<NewsScoreList>
{
    private NewsScoreList(string value) : base(value)
    {
    }

    public static readonly NewsScoreList High = new("High");

    public static readonly NewsScoreList Medium = new("Medium");

    public static readonly NewsScoreList Low = new("Low");

    public static readonly NewsScoreList All = new("all");

    public TResult Match<TResult>(Func<TResult> onHigh,
        Func<TResult> onMedium,
        Func<TResult> onLow,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == High => onHigh(),
            _ when this == Medium => onMedium(),
            _ when this == Low => onLow(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onHigh, Action onMedium, Action onLow, Action onAll, Action<string> otherwise)
    {
        if (this == High) onHigh();
        else if (this == Medium) onMedium();
        else if (this == Low) onLow();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
