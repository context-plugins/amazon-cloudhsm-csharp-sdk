<!-- Generated file — do not edit; regenerated with the SDK. -->

# HsmApi — operations

Accessor: `client.HsmApi` · Source: `src/AmazonCloudhsm/Api/HsmApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateHsm

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateHsm(CreateHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateHsmError>> CreateHsmAsResult(CreateHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateHsmError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateHsmOperationRequest` | `src/AmazonCloudhsm/Requests/HsmApi/CreateHsmOperationRequest.cs` |
| `XAmzTargetAmazonCloudHsmHsmApi` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetAmazonCloudHsmHsmApi.cs` |
| `CreateHsmError` | `src/AmazonCloudhsm/Errors/CreateHsmError.cs` |

### DeleteHsm

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteHsm(DeleteHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteHsmError>> DeleteHsmAsResult(DeleteHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteHsmError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteHsmOperationRequest` | `src/AmazonCloudhsm/Requests/HsmApi/DeleteHsmOperationRequest.cs` |
| `XAmzTargetDeleteHsm` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetDeleteHsm.cs` |
| `DeleteHsmError` | `src/AmazonCloudhsm/Errors/DeleteHsmError.cs` |

### DescribeHsm

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeHsm(DescribeHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeHsmError>> DescribeHsmAsResult(DescribeHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeHsmError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeHsmOperationRequest` | `src/AmazonCloudhsm/Requests/HsmApi/DescribeHsmOperationRequest.cs` |
| `XAmzTargetDescribeHsm` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetDescribeHsm.cs` |
| `DescribeHsmError` | `src/AmazonCloudhsm/Errors/DescribeHsmError.cs` |

### ListHsms

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListHsms(ListHsmsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListHsmsError>> ListHsmsAsResult(ListHsmsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListHsmsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHsmsOperationRequest` | `src/AmazonCloudhsm/Requests/HsmApi/ListHsmsOperationRequest.cs` |
| `XAmzTargetListHsms` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetListHsms.cs` |
| `ListHsmsError` | `src/AmazonCloudhsm/Errors/ListHsmsError.cs` |

### ModifyHsm

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ModifyHsm(ModifyHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyHsmError>> ModifyHsmAsResult(ModifyHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyHsmError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyHsmOperationRequest` | `src/AmazonCloudhsm/Requests/HsmApi/ModifyHsmOperationRequest.cs` |
| `XAmzTargetModifyHsm` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetModifyHsm.cs` |
| `ModifyHsmError` | `src/AmazonCloudhsm/Errors/ModifyHsmError.cs` |

