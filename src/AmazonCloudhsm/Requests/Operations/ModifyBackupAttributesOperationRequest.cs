using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Operations;

/// <summary>
/// The inputs of the ModifyBackupAttributes operation.
/// </summary>
public sealed record ModifyBackupAttributesOperationRequest
{
    public required XAmzTargetModifyBackupAttributes XAmzTarget { get; init; }
}
