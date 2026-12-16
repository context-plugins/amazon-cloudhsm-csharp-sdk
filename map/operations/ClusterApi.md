<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClusterApi — operations

Accessor: `client.ClusterApi` · Source: `src/AmazonCloudhsm/Api/ClusterApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCluster(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateClusterError>> CreateClusterAsResult(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClusterOperationRequest` | `src/AmazonCloudhsm/Requests/ClusterApi/CreateClusterOperationRequest.cs` |
| `XAmzTargetAmazonCloudHsmClusterApi` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetAmazonCloudHsmClusterApi.cs` |
| `CreateClusterError` | `src/AmazonCloudhsm/Errors/CreateClusterError.cs` |

### DeleteCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCluster(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteClusterError>> DeleteClusterAsResult(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterOperationRequest` | `src/AmazonCloudhsm/Requests/ClusterApi/DeleteClusterOperationRequest.cs` |
| `XAmzTargetDeleteCluster` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetDeleteCluster.cs` |
| `DeleteClusterError` | `src/AmazonCloudhsm/Errors/DeleteClusterError.cs` |

### DescribeClusters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClusters(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeClustersError>> DescribeClustersAsResult(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClustersOperationRequest` | `src/AmazonCloudhsm/Requests/ClusterApi/DescribeClustersOperationRequest.cs` |
| `XAmzTargetDescribeClusters` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetDescribeClusters.cs` |
| `DescribeClustersError` | `src/AmazonCloudhsm/Errors/DescribeClustersError.cs` |

### ModifyCluster

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyCluster(ModifyClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyClusterError>> ModifyClusterAsResult(ModifyClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyClusterOperationRequest` | `src/AmazonCloudhsm/Requests/ClusterApi/ModifyClusterOperationRequest.cs` |
| `XAmzTargetModifyCluster` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetModifyCluster.cs` |
| `ModifyClusterError` | `src/AmazonCloudhsm/Errors/ModifyClusterError.cs` |

