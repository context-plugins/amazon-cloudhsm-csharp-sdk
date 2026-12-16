<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourcePolicy — operations

Accessor: `client.ResourcePolicy` · Source: `src/AmazonCloudhsm/Api/ResourcePolicy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcePolicy(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteResourcePolicyError>> DeleteResourcePolicyAsResult(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourcePolicyOperationRequest` | `src/AmazonCloudhsm/Requests/ResourcePolicy/DeleteResourcePolicyOperationRequest.cs` |
| `XAmzTargetAmazonCloudHsmResourcePolicyApi` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetAmazonCloudHsmResourcePolicyApi.cs` |
| `DeleteResourcePolicyError` | `src/AmazonCloudhsm/Errors/DeleteResourcePolicyError.cs` |

### GetResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePolicy(GetResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetResourcePolicyError>> GetResourcePolicyAsResult(GetResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePolicyOperationRequest` | `src/AmazonCloudhsm/Requests/ResourcePolicy/GetResourcePolicyOperationRequest.cs` |
| `XAmzTargetGetResourcePolicy` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetGetResourcePolicy.cs` |
| `GetResourcePolicyError` | `src/AmazonCloudhsm/Errors/GetResourcePolicyError.cs` |

### PutResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicy(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutResourcePolicyError>> PutResourcePolicyAsResult(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicyOperationRequest` | `src/AmazonCloudhsm/Requests/ResourcePolicy/PutResourcePolicyOperationRequest.cs` |
| `XAmzTargetPutResourcePolicy` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetPutResourcePolicy.cs` |
| `PutResourcePolicyError` | `src/AmazonCloudhsm/Errors/PutResourcePolicyError.cs` |

