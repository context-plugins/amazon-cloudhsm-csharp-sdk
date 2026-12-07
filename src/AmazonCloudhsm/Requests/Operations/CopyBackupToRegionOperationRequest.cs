using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Operations;

/// <summary>
/// The inputs of the CopyBackupToRegion operation.
/// </summary>
public sealed record CopyBackupToRegionOperationRequest
{
    public required XAmzTargetAmazonCloudHsmOperationsApi XAmzTarget { get; init; }
}
