<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hapg — operations

Accessor: `client.Hapg` · Source: `src/AmazonCloudhsm/Api/Hapg.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateHapg

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateHapg(CreateHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateHapgError>> CreateHapgAsResult(CreateHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateHapgError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateHapgOperationRequest` | `src/AmazonCloudhsm/Requests/Hapg/CreateHapgOperationRequest.cs` |
| `XAmzTargetAmazonCloudHsmHapgApi` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetAmazonCloudHsmHapgApi.cs` |
| `CreateHapgError` | `src/AmazonCloudhsm/Errors/CreateHapgError.cs` |

### DeleteHapg

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteHapg(DeleteHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteHapgError>> DeleteHapgAsResult(DeleteHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteHapgError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteHapgOperationRequest` | `src/AmazonCloudhsm/Requests/Hapg/DeleteHapgOperationRequest.cs` |
| `XAmzTargetDeleteHapg` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetDeleteHapg.cs` |
| `DeleteHapgError` | `src/AmazonCloudhsm/Errors/DeleteHapgError.cs` |

### DescribeHapg

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeHapg(DescribeHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeHapgError>> DescribeHapgAsResult(DescribeHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeHapgError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeHapgOperationRequest` | `src/AmazonCloudhsm/Requests/Hapg/DescribeHapgOperationRequest.cs` |
| `XAmzTargetDescribeHapg` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetDescribeHapg.cs` |
| `DescribeHapgError` | `src/AmazonCloudhsm/Errors/DescribeHapgError.cs` |

### ListHapgs

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListHapgs(ListHapgsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListHapgsError>> ListHapgsAsResult(ListHapgsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListHapgsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHapgsOperationRequest` | `src/AmazonCloudhsm/Requests/Hapg/ListHapgsOperationRequest.cs` |
| `XAmzTargetListHapgs` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetListHapgs.cs` |
| `ListHapgsError` | `src/AmazonCloudhsm/Errors/ListHapgsError.cs` |

### ModifyHapg

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ModifyHapg(ModifyHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyHapgError>> ModifyHapgAsResult(ModifyHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyHapgError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyHapgOperationRequest` | `src/AmazonCloudhsm/Requests/Hapg/ModifyHapgOperationRequest.cs` |
| `XAmzTargetModifyHapg` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetModifyHapg.cs` |
| `ModifyHapgError` | `src/AmazonCloudhsm/Errors/ModifyHapgError.cs` |

