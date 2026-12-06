<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListGeneration — operations

Accessor: `client.ListGeneration` · Source: `src/AktaPro/Api/ListGeneration.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GenerateCompanyList

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `GenerateCompanyList(GenerateCompanyListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ListGenerationResponse`
- **Error**: `ApiException<GenerateCompanyListError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateCompanyListRequest` | `src/AktaPro/Requests/ListGeneration/GenerateCompanyListRequest.cs` |
| `ListGenerationRequest` | `src/AktaPro/Models/ListGenerationRequest.cs` |
| `ListGenerationResponse` | `src/AktaPro/Models/ListGenerationResponse.cs` |
| `GenerateCompanyListError` | `src/AktaPro/Errors/GenerateCompanyListError.cs` |
| `Error` | `src/AktaPro/Models/Error.cs` |

### TranslateQuery

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `TranslateQuery(TranslateQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `TranslateQueryResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `TranslateQueryOperationRequest` | `src/AktaPro/Requests/ListGeneration/TranslateQueryOperationRequest.cs` |
| `TranslateQueryRequest` | `src/AktaPro/Models/TranslateQueryRequest.cs` |
| `TranslateQueryResponse` | `src/AktaPro/Models/TranslateQueryResponse.cs` |

