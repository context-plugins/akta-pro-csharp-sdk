<!-- Generated file — do not edit; regenerated with the SDK. -->

# Company — operations

Accessor: `client.Company` · Source: `src/AktaPro/Api/Company.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompanyEnrichment

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `CompanyEnrichment(CompanyEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Company`
- **Query params (wire ← C#)**: `company` ← `Company`, `sections` ← `Sections`
- **Returns**: `V1CompanyEnrichmentResponse`
- **Error**: `ApiException<CompanyEnrichmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompanyEnrichmentRequest` | `src/AktaPro/Requests/Company/CompanyEnrichmentRequest.cs` |
| `V1CompanyEnrichmentResponse` | `src/AktaPro/Models/V1CompanyEnrichmentResponse.cs` |
| `CompanyEnrichmentError` | `src/AktaPro/Errors/CompanyEnrichmentError.cs` |

### CompanySearch

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `CompanySearch(CompanySearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`
- **Returns**: `V1CompanySearchResponse`
- **Error**: `ApiException<CompanySearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompanySearchRequest` | `src/AktaPro/Requests/Company/CompanySearchRequest.cs` |
| `V1CompanySearchResponse` | `src/AktaPro/Models/V1CompanySearchResponse.cs` |
| `CompanySearchError` | `src/AktaPro/Errors/CompanySearchError.cs` |

### CreateCompanyAdditionRequest

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `CreateCompanyAdditionRequest(CreateCompanyAdditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `V1CompanyAdditionRequestsResponse`
- **Error**: `ApiException<CreateCompanyAdditionRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCompanyAdditionRequest` | `src/AktaPro/Requests/Company/CreateCompanyAdditionRequest.cs` |
| `CompanyAdditionRequest` | `src/AktaPro/Models/CompanyAdditionRequest.cs` |
| `V1CompanyAdditionRequestsResponse` | `src/AktaPro/Models/V1CompanyAdditionRequestsResponse.cs` |
| `CreateCompanyAdditionRequestError` | `src/AktaPro/Errors/CreateCompanyAdditionRequestError.cs` |

### GetHeadcountTrends

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `GetHeadcountTrends(GetHeadcountTrendsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Company`
- **Query params (wire ← C#)**: `company` ← `Company`
- **Returns**: `V1CompanyHeadcountTrendsResponse`
- **Error**: `ApiException<GetHeadcountTrendsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHeadcountTrendsRequest` | `src/AktaPro/Requests/Company/GetHeadcountTrendsRequest.cs` |
| `V1CompanyHeadcountTrendsResponse` | `src/AktaPro/Models/V1CompanyHeadcountTrendsResponse.cs` |
| `GetHeadcountTrendsError` | `src/AktaPro/Errors/GetHeadcountTrendsError.cs` |

### GetJobPosts

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `GetJobPosts(GetJobPostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Company`
- **Query params (wire ← C#)**: `company` ← `Company`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `V1CompanyJobsResponse`
- **Error**: `ApiException<GetJobPostsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobPostsRequest` | `src/AktaPro/Requests/Company/GetJobPostsRequest.cs` |
| `V1CompanyJobsResponse` | `src/AktaPro/Models/V1CompanyJobsResponse.cs` |
| `GetJobPostsError` | `src/AktaPro/Errors/GetJobPostsError.cs` |

### GetSocialPosts

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `GetSocialPosts(GetSocialPostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Company`
- **Query params (wire ← C#)**: `company` ← `Company`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `V1CompanyPostsResponse`
- **Error**: `ApiException<GetSocialPostsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSocialPostsRequest` | `src/AktaPro/Requests/Company/GetSocialPostsRequest.cs` |
| `V1CompanyPostsResponse` | `src/AktaPro/Models/V1CompanyPostsResponse.cs` |
| `GetSocialPostsError` | `src/AktaPro/Errors/GetSocialPostsError.cs` |

### GetWebsiteTraffic

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `GetWebsiteTraffic(GetWebsiteTrafficRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Company`
- **Query params (wire ← C#)**: `company` ← `Company`
- **Returns**: `V1CompanyWebsiteTrafficResponse`
- **Error**: `ApiException<GetWebsiteTrafficError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebsiteTrafficRequest` | `src/AktaPro/Requests/Company/GetWebsiteTrafficRequest.cs` |
| `V1CompanyWebsiteTrafficResponse` | `src/AktaPro/Models/V1CompanyWebsiteTrafficResponse.cs` |
| `GetWebsiteTrafficError` | `src/AktaPro/Errors/GetWebsiteTrafficError.cs` |

### IndustrySearch

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `IndustrySearch(IndustrySearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `level` ← `Level`
- **Returns**: `V1IndustrySearchResponse`
- **Error**: `ApiException<IndustrySearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IndustrySearchRequest` | `src/AktaPro/Requests/Company/IndustrySearchRequest.cs` |
| `V1IndustrySearchResponse` | `src/AktaPro/Models/V1IndustrySearchResponse.cs` |
| `IndustrySearchError` | `src/AktaPro/Errors/IndustrySearchError.cs` |

