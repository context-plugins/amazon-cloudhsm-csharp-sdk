using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Hapg;

/// <summary>
/// The inputs of the ModifyHapg operation.
/// </summary>
public sealed record ModifyHapgOperationRequest
{
    public required XAmzTargetModifyHapg XAmzTarget { get; init; }
}
