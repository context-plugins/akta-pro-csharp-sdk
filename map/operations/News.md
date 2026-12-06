<!-- Generated file — do not edit; regenerated with the SDK. -->

# News — operations

Accessor: `client.News` · Source: `src/AktaPro/Api/News.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetNews

- **Auth**: `options.XApiKeyAuth`
- **Signature**: `GetNews(GetNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `company` ← `Company`, `primary_company` ← `PrimaryCompany`, `industry` ← `Industry`, `query` ← `Query`, `title` ← `Title`, `start_date` ← `StartDate`, `end_date` ← `EndDate`, `limit` ← `Limit`, `offset` ← `Offset`, `group_articles` ← `GroupArticles`, `news_score_list` ← `NewsScoreList`, `countries` ← `Countries`, `blacklisted` ← `Blacklisted`, `type_list` ← `TypeList`, `sentiment_list` ← `SentimentList`, `entity_person_list` ← `EntityPersonList`, `entity_location_list` ← `EntityLocationList`, `entity_product_list` ← `EntityProductList`, `entity_event_list` ← `EntityEventList`, `naics_code_list` ← `NaicsCodeList`, `sic_code_list` ← `SicCodeList`, `iptc_code_list` ← `IptcCodeList`, `iab_code_list` ← `IabCodeList`
- **Returns**: `V1NewsResponse`
- **Error**: `ApiException<GetNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsRequest` | `src/AktaPro/Requests/News/GetNewsRequest.cs` |
| `NewsScoreList` | `src/AktaPro/Models/Enums/NewsScoreList.cs` |
| `V1NewsResponse` | `src/AktaPro/Models/V1NewsResponse.cs` |
| `GetNewsError` | `src/AktaPro/Errors/GetNewsError.cs` |

