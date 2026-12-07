using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the GetResourcePolicy operation.
/// </summary>
public sealed record GetResourcePolicyOperationRequest
{
    public required XAmzTargetGetResourcePolicy XAmzTarget { get; init; }
}
