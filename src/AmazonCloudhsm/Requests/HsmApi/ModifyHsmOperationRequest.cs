using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.HsmApi;

/// <summary>
/// The inputs of the ModifyHsm operation.
/// </summary>
public sealed record ModifyHsmOperationRequest
{
    public required XAmzTargetModifyHsm XAmzTarget { get; init; }
}
