<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReviewsApi — operations

Accessor: `client.ReviewsApi` · Source: `src/AktaPro/Api/ReviewsApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetEmployeeReviews

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `GetEmployeeReviews(GetEmployeeReviewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Company`
- **Query params (wire ← C#)**: `company` ← `Company`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `V1CompanyEmployeeReviewsResponse`
- **Error**: `ApiException<GetEmployeeReviewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEmployeeReviewsRequest` | `src/AktaPro/Requests/ReviewsApi/GetEmployeeReviewsRequest.cs` |
| `V1CompanyEmployeeReviewsResponse` | `src/AktaPro/Models/V1CompanyEmployeeReviewsResponse.cs` |
| `GetEmployeeReviewsError` | `src/AktaPro/Errors/GetEmployeeReviewsError.cs` |

### GetProductReviews

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `GetProductReviews(GetProductReviewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Company`
- **Query params (wire ← C#)**: `company` ← `Company`, `products` ← `Products`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `V1CompanyProductReviewsResponse`
- **Error**: `ApiException<GetProductReviewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProductReviewsRequest` | `src/AktaPro/Requests/ReviewsApi/GetProductReviewsRequest.cs` |
| `V1CompanyProductReviewsResponse` | `src/AktaPro/Models/V1CompanyProductReviewsResponse.cs` |
| `GetProductReviewsError` | `src/AktaPro/Errors/GetProductReviewsError.cs` |

