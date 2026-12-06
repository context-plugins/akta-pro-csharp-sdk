using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AktaPro.Core.ErrorResponse;
using AktaPro.Core.Models;
using AktaPro.Models;

namespace AktaPro.Errors;

public sealed class GenerateCompanyListError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private GenerateCompanyListError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static GenerateCompanyListError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static GenerateCompanyListError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GenerateCompanyListError)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GenerateCompanyListError)} holds no value.");
    }

    private static Task<GenerateCompanyListError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Error>().As(AsError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GenerateCompanyListError> Response { get; } = new(Create);
}
