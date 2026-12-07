using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.LunaClient;

/// <summary>
/// The inputs of the ModifyLunaClient operation.
/// </summary>
public sealed record ModifyLunaClientOperationRequest
{
    public required XAmzTargetModifyLunaClient XAmzTarget { get; init; }
}
