# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AktaProClient](src/AktaPro/AktaProClient.cs)

## Company

> Source: [Company](src/AktaPro/Api/Company.cs)

<details>
<summary><code>Task&lt;V1CompanyEnrichmentResponse&gt; CompanyEnrichment(CompanyEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve structured company data — firmographics, funding, headcount, web traffic, business model, and financials.
Specify which sections you need; only requested sections are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Company.CompanyEnrichment(new CompanyEnrichmentRequest
    {
        Company = "some example string",
    });
    // TODO: Handle 'response' of type V1CompanyEnrichmentResponse
}
catch (ApiException<CompanyEnrichmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompanyEnrichmentRequest](src/AktaPro/Requests/Company/CompanyEnrichmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1CompanyEnrichmentResponse](src/AktaPro/Models/V1CompanyEnrichmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[CompanyEnrichmentError](src/AktaPro/Errors/CompanyEnrichmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1CompanySearchResponse&gt; CompanySearch(CompanySearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resolve a company name, website domain, or UUID into a structured company record.
This is a free endpoint — it does not consume API credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Company.CompanySearch(new CompanySearchRequest { Query = "some example string" });
    // TODO: Handle 'response' of type V1CompanySearchResponse
}
catch (ApiException<CompanySearchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompanySearchRequest](src/AktaPro/Requests/Company/CompanySearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1CompanySearchResponse](src/AktaPro/Models/V1CompanySearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[CompanySearchError](src/AktaPro/Errors/CompanySearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1CompanyAdditionRequestsResponse&gt; CreateCompanyAdditionRequest(CreateCompanyAdditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a company that is not yet in akta.pro's database to be added, returning a request ID to track, or the existing company if it is already present.
This is a free endpoint — it does not consume API credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Company.CreateCompanyAdditionRequest(new CreateCompanyAdditionRequest
    {
        Body = new CompanyAdditionRequest { CompanyName = "some example string", Website = "some example string" },
    });
    // TODO: Handle 'response' of type V1CompanyAdditionRequestsResponse
}
catch (ApiException<CreateCompanyAdditionRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCompanyAdditionRequest](src/AktaPro/Requests/Company/CreateCompanyAdditionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1CompanyAdditionRequestsResponse](src/AktaPro/Models/V1CompanyAdditionRequestsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[CreateCompanyAdditionRequestError](src/AktaPro/Errors/CreateCompanyAdditionRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1CompanyHeadcountTrendsResponse&gt; GetHeadcountTrends(GetHeadcountTrendsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches a company's LinkedIn-sourced headcount data, including total employee count, historical growth trends, and a functional breakdown of the workforce.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Company.GetHeadcountTrends(new GetHeadcountTrendsRequest
    {
        Company = "some example string",
    });
    // TODO: Handle 'response' of type V1CompanyHeadcountTrendsResponse
}
catch (ApiException<GetHeadcountTrendsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHeadcountTrendsRequest](src/AktaPro/Requests/Company/GetHeadcountTrendsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1CompanyHeadcountTrendsResponse](src/AktaPro/Models/V1CompanyHeadcountTrendsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[GetHeadcountTrendsError](src/AktaPro/Errors/GetHeadcountTrendsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1CompanyJobsResponse&gt; GetJobPosts(GetJobPostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches live LinkedIn and Indeed job listings for a company, including title, location, description, compensation, experience level, and extracted key skills.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Company.GetJobPosts(new GetJobPostsRequest { Company = "some example string" });
    // TODO: Handle 'response' of type V1CompanyJobsResponse
}
catch (ApiException<GetJobPostsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobPostsRequest](src/AktaPro/Requests/Company/GetJobPostsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1CompanyJobsResponse](src/AktaPro/Models/V1CompanyJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[GetJobPostsError](src/AktaPro/Errors/GetJobPostsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1CompanyPostsResponse&gt; GetSocialPosts(GetSocialPostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches social media posts published by a company, including content type, text, publish date, paid/repost flags, an AI classification, and detailed engagement metrics.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Company.GetSocialPosts(new GetSocialPostsRequest { Company = "some example string" });
    // TODO: Handle 'response' of type V1CompanyPostsResponse
}
catch (ApiException<GetSocialPostsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSocialPostsRequest](src/AktaPro/Requests/Company/GetSocialPostsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1CompanyPostsResponse](src/AktaPro/Models/V1CompanyPostsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[GetSocialPostsError](src/AktaPro/Errors/GetSocialPostsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1CompanyWebsiteTrafficResponse&gt; GetWebsiteTraffic(GetWebsiteTrafficRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches a company's website traffic signals, including engagement metrics, historical monthly visit estimates, and a breakdown of traffic by acquisition source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Company.GetWebsiteTraffic(new GetWebsiteTrafficRequest
    {
        Company = "some example string",
    });
    // TODO: Handle 'response' of type V1CompanyWebsiteTrafficResponse
}
catch (ApiException<GetWebsiteTrafficError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebsiteTrafficRequest](src/AktaPro/Requests/Company/GetWebsiteTrafficRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1CompanyWebsiteTrafficResponse](src/AktaPro/Models/V1CompanyWebsiteTrafficResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[GetWebsiteTrafficError](src/AktaPro/Errors/GetWebsiteTrafficError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1IndustrySearchResponse&gt; IndustrySearch(IndustrySearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resolves an industry from a free-text query and returns matching industry codes ranked by similarity.
This is a free endpoint — it does not consume API credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Company.IndustrySearch(new IndustrySearchRequest { Query = "some example string" });
    // TODO: Handle 'response' of type V1IndustrySearchResponse
}
catch (ApiException<IndustrySearchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IndustrySearchRequest](src/AktaPro/Requests/Company/IndustrySearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1IndustrySearchResponse](src/AktaPro/Models/V1IndustrySearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[IndustrySearchError](src/AktaPro/Errors/IndustrySearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListGeneration

> Source: [ListGeneration](src/AktaPro/Api/ListGeneration.cs)

<details>
<summary><code>Task&lt;ListGenerationResponse&gt; GenerateCompanyList(GenerateCompanyListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Build targeted company lists using structured filters or natural language queries, with optional data enrichment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListGeneration.GenerateCompanyList(new GenerateCompanyListRequest
    {
        Body = new ListGenerationRequest(),
    });
    // TODO: Handle 'response' of type ListGenerationResponse
}
catch (ApiException<GenerateCompanyListError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateCompanyListRequest](src/AktaPro/Requests/ListGeneration/GenerateCompanyListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGenerationResponse](src/AktaPro/Models/ListGenerationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[GenerateCompanyListError](src/AktaPro/Errors/GenerateCompanyListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TranslateQueryResponse&gt; TranslateQuery(TranslateQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Converts natural language queries into structured filter conditions for the List Generation API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListGeneration.TranslateQuery(new TranslateQueryOperationRequest
    {
        Body = new TranslateQueryRequest { Query = "some example string" },
    });
    // TODO: Handle 'response' of type TranslateQueryResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TranslateQueryOperationRequest](src/AktaPro/Requests/ListGeneration/TranslateQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TranslateQueryResponse](src/AktaPro/Models/TranslateQueryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AktaPro/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## News

> Source: [News](src/AktaPro/Api/News.cs)

<details>
<summary><code>Task&lt;V1NewsResponse&gt; GetNews(GetNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch enriched news articles for a company or industry. Each article includes AI-generated summary, full text, sentiment, event tags, industry classifications, and resolved company mentions.
Results are returned synchronously — no polling required.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.News.GetNews(new GetNewsRequest());
    // TODO: Handle 'response' of type V1NewsResponse
}
catch (ApiException<GetNewsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsRequest](src/AktaPro/Requests/News/GetNewsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1NewsResponse](src/AktaPro/Models/V1NewsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[GetNewsError](src/AktaPro/Errors/GetNewsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ReviewsApi

> Source: [ReviewsApi](src/AktaPro/Api/ReviewsApi.cs)

<details>
<summary><code>Task&lt;V1CompanyEmployeeReviewsResponse&gt; GetEmployeeReviews(GetEmployeeReviewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch a company's employee review data including overall ratings, dimension-level ratings (culture, work-life balance, senior management and more) and individual employee reviews.
Results are returned in the API response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ReviewsApi.GetEmployeeReviews(new GetEmployeeReviewsRequest
    {
        Company = "some example string",
    });
    // TODO: Handle 'response' of type V1CompanyEmployeeReviewsResponse
}
catch (ApiException<GetEmployeeReviewsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEmployeeReviewsRequest](src/AktaPro/Requests/ReviewsApi/GetEmployeeReviewsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1CompanyEmployeeReviewsResponse](src/AktaPro/Models/V1CompanyEmployeeReviewsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[GetEmployeeReviewsError](src/AktaPro/Errors/GetEmployeeReviewsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1CompanyProductReviewsResponse&gt; GetProductReviews(GetProductReviewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches a company's product catalog and detailed reviews per product including ratings, star distribution, pros, cons, pricing and individual review content.
Results are returned in the API response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ReviewsApi.GetProductReviews(new GetProductReviewsRequest
    {
        Company = "some example string",
    });
    // TODO: Handle 'response' of type V1CompanyProductReviewsResponse
}
catch (ApiException<GetProductReviewsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProductReviewsRequest](src/AktaPro/Requests/ReviewsApi/GetProductReviewsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1CompanyProductReviewsResponse](src/AktaPro/Models/V1CompanyProductReviewsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[GetProductReviewsError](src/AktaPro/Errors/GetProductReviewsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SupportingApIs

> Source: [SupportingApIs](src/AktaPro/Api/SupportingApIs.cs)

<details>
<summary><code>Task&lt;V1StatusResponse&gt; GetRequestStatus(GetRequestStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current status of an asynchronous request, such as a company addition request, by its request ID.
This is a free endpoint — it does not consume API credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupportingApIs.GetRequestStatus(new GetRequestStatusRequest
    {
        RequestId = "some example string",
    });
    // TODO: Handle 'response' of type V1StatusResponse
}
catch (ApiException<GetRequestStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRequestStatusRequest](src/AktaPro/Requests/SupportingApIs/GetRequestStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1StatusResponse](src/AktaPro/Models/V1StatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AktaPro/Core/Exceptions/ApiException.cs)&lt;[GetRequestStatusError](src/AktaPro/Errors/GetRequestStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

