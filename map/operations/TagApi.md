<!-- Generated file — do not edit; regenerated with the SDK. -->

# TagApi — operations

Accessor: `client.TagApi` · Source: `src/AmazonCloudhsm/Api/TagApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTagsToResource

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddTagsToResource(AddTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddTagsToResourceError>> AddTagsToResourceAsResult(AddTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTagsToResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsToResourceOperationRequest` | `src/AmazonCloudhsm/Requests/TagApi/AddTagsToResourceOperationRequest.cs` |
| `XAmzTargetAmazonCloudHsmTagApi` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetAmazonCloudHsmTagApi.cs` |
| `AddTagsToResourceError` | `src/AmazonCloudhsm/Errors/AddTagsToResourceError.cs` |

### ListTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListTags(ListTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsError>> ListTagsAsResult(ListTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsOperationRequest` | `src/AmazonCloudhsm/Requests/TagApi/ListTagsOperationRequest.cs` |
| `XAmzTargetListTags` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetListTags.cs` |
| `ListTagsError` | `src/AmazonCloudhsm/Errors/ListTagsError.cs` |

### ListTagsForResource

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonCloudhsm/Requests/TagApi/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonCloudhsm/Errors/ListTagsForResourceError.cs` |

### RemoveTagsFromResource

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTagsFromResource(RemoveTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveTagsFromResourceError>> RemoveTagsFromResourceAsResult(RemoveTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTagsFromResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsFromResourceOperationRequest` | `src/AmazonCloudhsm/Requests/TagApi/RemoveTagsFromResourceOperationRequest.cs` |
| `XAmzTargetRemoveTagsFromResource` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetRemoveTagsFromResource.cs` |
| `RemoveTagsFromResourceError` | `src/AmazonCloudhsm/Errors/RemoveTagsFromResourceError.cs` |

