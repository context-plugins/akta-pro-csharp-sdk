<!-- Generated file — do not edit; regenerated with the SDK. -->

# SupportingApIs — operations

Accessor: `client.SupportingApIs` · Source: `src/AktaPro/Api/SupportingApIs.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRequestStatus

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `GetRequestStatus(GetRequestStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestId`
- **Returns**: `V1StatusResponse`
- **Error**: `ApiException<GetRequestStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRequestStatusRequest` | `src/AktaPro/Requests/SupportingApIs/GetRequestStatusRequest.cs` |
| `V1StatusResponse` | `src/AktaPro/Models/V1StatusResponse.cs` |
| `GetRequestStatusError` | `src/AktaPro/Errors/GetRequestStatusError.cs` |

