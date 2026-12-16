<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCloudhsm/Api/Operations.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CopyBackupToRegion

- **Auth**: `options.Sigv4`
- **Signature**: `CopyBackupToRegion(CopyBackupToRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CopyBackupToRegionError>> CopyBackupToRegionAsResult(CopyBackupToRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopyBackupToRegionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyBackupToRegionOperationRequest` | `src/AmazonCloudhsm/Requests/Operations/CopyBackupToRegionOperationRequest.cs` |
| `XAmzTargetAmazonCloudHsmOperationsApi` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetAmazonCloudHsmOperationsApi.cs` |
| `CopyBackupToRegionError` | `src/AmazonCloudhsm/Errors/CopyBackupToRegionError.cs` |

### GetConfig

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetConfig(GetConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetConfigError>> GetConfigAsResult(GetConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConfigOperationRequest` | `src/AmazonCloudhsm/Requests/Operations/GetConfigOperationRequest.cs` |
| `XAmzTargetGetConfig` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetGetConfig.cs` |
| `GetConfigError` | `src/AmazonCloudhsm/Errors/GetConfigError.cs` |

### InitializeCluster

- **Auth**: `options.Sigv4`
- **Signature**: `InitializeCluster(InitializeClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, InitializeClusterError>> InitializeClusterAsResult(InitializeClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InitializeClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InitializeClusterOperationRequest` | `src/AmazonCloudhsm/Requests/Operations/InitializeClusterOperationRequest.cs` |
| `XAmzTargetInitializeCluster` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetInitializeCluster.cs` |
| `InitializeClusterError` | `src/AmazonCloudhsm/Errors/InitializeClusterError.cs` |

### ListAvailableZones

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAvailableZones(ListAvailableZonesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAvailableZonesError>> ListAvailableZonesAsResult(ListAvailableZonesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAvailableZonesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAvailableZonesRequest` | `src/AmazonCloudhsm/Requests/Operations/ListAvailableZonesRequest.cs` |
| `XAmzTargetListAvailableZones` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetListAvailableZones.cs` |
| `ListAvailableZonesError` | `src/AmazonCloudhsm/Errors/ListAvailableZonesError.cs` |

### ModifyBackupAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyBackupAttributes(ModifyBackupAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyBackupAttributesError>> ModifyBackupAttributesAsResult(ModifyBackupAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyBackupAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyBackupAttributesOperationRequest` | `src/AmazonCloudhsm/Requests/Operations/ModifyBackupAttributesOperationRequest.cs` |
| `XAmzTargetModifyBackupAttributes` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetModifyBackupAttributes.cs` |
| `ModifyBackupAttributesError` | `src/AmazonCloudhsm/Errors/ModifyBackupAttributesError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonCloudhsm/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonCloudhsm/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResourceError>> UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonCloudhsm/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonCloudhsm/Errors/UntagResourceError.cs` |

