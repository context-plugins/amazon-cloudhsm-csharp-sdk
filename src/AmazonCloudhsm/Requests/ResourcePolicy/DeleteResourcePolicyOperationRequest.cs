using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyOperationRequest
{
    public required XAmzTargetAmazonCloudHsmResourcePolicyApi XAmzTarget { get; init; }
}
