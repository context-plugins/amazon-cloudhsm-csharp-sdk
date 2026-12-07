using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Operations;

/// <summary>
/// The inputs of the InitializeCluster operation.
/// </summary>
public sealed record InitializeClusterOperationRequest
{
    public required XAmzTargetInitializeCluster XAmzTarget { get; init; }
}
