using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.BackupApi;

/// <summary>
/// The inputs of the DescribeBackups operation.
/// </summary>
public sealed record DescribeBackupsOperationRequest
{
    public required XAmzTargetDescribeBackups XAmzTarget { get; init; }
}
