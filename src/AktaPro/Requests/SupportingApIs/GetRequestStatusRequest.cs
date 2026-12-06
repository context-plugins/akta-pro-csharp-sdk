namespace AktaPro.Requests.SupportingApIs;

/// <summary>
/// The inputs of the GetRequestStatus operation.
/// </summary>
public sealed record GetRequestStatusRequest
{
    /// <summary>
    /// The unique identifier of the request to check, returned when the original request was submitted. Example: 2db01b38-5c81-4b3f-b76d-8b36aeed603b
    /// </summary>
    public required string RequestId { get; init; }
}
