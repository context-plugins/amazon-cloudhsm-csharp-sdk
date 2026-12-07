using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyOperationRequest
{
    public required XAmzTargetPutResourcePolicy XAmzTarget { get; init; }
}
