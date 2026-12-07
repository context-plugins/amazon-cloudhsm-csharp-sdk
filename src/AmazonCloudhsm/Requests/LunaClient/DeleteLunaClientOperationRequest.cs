using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.LunaClient;

/// <summary>
/// The inputs of the DeleteLunaClient operation.
/// </summary>
public sealed record DeleteLunaClientOperationRequest
{
    public required XAmzTargetDeleteLunaClient XAmzTarget { get; init; }
}
