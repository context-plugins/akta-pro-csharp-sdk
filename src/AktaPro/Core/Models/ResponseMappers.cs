using AktaPro.Core.ErrorResponse;
using AktaPro.Core.Response;

namespace AktaPro.Core.Models;

internal sealed class ResponseMappers<TResponse, TError>
{
    public IResponse<TResponse> Success { get; }
    public IErrorResponse<TError> Error { get; }

    public ResponseMappers(IResponse<TResponse> success, IErrorResponse<TError> error)
    {
        Success = success;
        Error = error;
    }
}

internal static class ResponseMappers
{
    public static ResponseMappers<TResponse, TError> Create<TResponse, TError>(IResponse<TResponse> success,
        IErrorResponse<TError> error) =>
        new(success, error);
}
