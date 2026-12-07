using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.BackupApi;

/// <summary>
/// The inputs of the DeleteBackup operation.
/// </summary>
public sealed record DeleteBackupOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
