using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.BackupApi;

/// <summary>
/// The inputs of the RestoreBackup operation.
/// </summary>
public sealed record RestoreBackupOperationRequest
{
    public required XAmzTargetRestoreBackup XAmzTarget { get; init; }
}
