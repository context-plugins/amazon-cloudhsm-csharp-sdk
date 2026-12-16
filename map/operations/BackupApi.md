<!-- Generated file — do not edit; regenerated with the SDK. -->

# BackupApi — operations

Accessor: `client.BackupApi` · Source: `src/AmazonCloudhsm/Api/BackupApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteBackup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBackup(DeleteBackupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteBackupError>> DeleteBackupAsResult(DeleteBackupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBackupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBackupOperationRequest` | `src/AmazonCloudhsm/Requests/BackupApi/DeleteBackupOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonCloudhsm/Models/Enums/XAmzTarget.cs` |
| `DeleteBackupError` | `src/AmazonCloudhsm/Errors/DeleteBackupError.cs` |

### DescribeBackups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeBackups(DescribeBackupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeBackupsError>> DescribeBackupsAsResult(DescribeBackupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeBackupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeBackupsOperationRequest` | `src/AmazonCloudhsm/Requests/BackupApi/DescribeBackupsOperationRequest.cs` |
| `XAmzTargetDescribeBackups` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetDescribeBackups.cs` |
| `DescribeBackupsError` | `src/AmazonCloudhsm/Errors/DescribeBackupsError.cs` |

### RestoreBackup

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreBackup(RestoreBackupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RestoreBackupError>> RestoreBackupAsResult(RestoreBackupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestoreBackupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreBackupOperationRequest` | `src/AmazonCloudhsm/Requests/BackupApi/RestoreBackupOperationRequest.cs` |
| `XAmzTargetRestoreBackup` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetRestoreBackup.cs` |
| `RestoreBackupError` | `src/AmazonCloudhsm/Errors/RestoreBackupError.cs` |

