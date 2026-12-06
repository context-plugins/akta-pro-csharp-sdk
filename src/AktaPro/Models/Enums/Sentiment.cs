using System;
using System.Text.Json.Serialization;
using AktaPro.Core.Enum;

namespace AktaPro.Models.Enums;

/// <summary>
/// Article-level sentiment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sentiment>))]
public sealed class Sentiment : OpenStringEnum<Sentiment>
{
    private Sentiment(string value) : base(value)
    {
    }

    public static readonly Sentiment Positive = new("positive");

    public static readonly Sentiment Negative = new("negative");

    public static readonly Sentiment Neutral = new("neutral");

    public TResult Match<TResult>(Func<TResult> onPositive,
        Func<TResult> onNegative,
        Func<TResult> onNeutral,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Positive => onPositive(),
            _ when this == Negative => onNegative(),
            _ when this == Neutral => onNeutral(),
            _ => otherwise(Value)
        };

    public void Match(Action onPositive, Action onNegative, Action onNeutral, Action<string> otherwise)
    {
        if (this == Positive) onPositive();
        else if (this == Negative) onNegative();
        else if (this == Neutral) onNeutral();
        else otherwise(Value);
    }
}
