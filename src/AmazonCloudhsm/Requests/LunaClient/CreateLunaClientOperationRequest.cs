using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.LunaClient;

/// <summary>
/// The inputs of the CreateLunaClient operation.
/// </summary>
public sealed record CreateLunaClientOperationRequest
{
    public required XAmzTargetAmazonCloudHsmLunaClientApi XAmzTarget { get; init; }
}
