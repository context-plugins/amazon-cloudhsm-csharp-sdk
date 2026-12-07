using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.ClusterApi;

/// <summary>
/// The inputs of the DeleteCluster operation.
/// </summary>
public sealed record DeleteClusterOperationRequest
{
    public required XAmzTargetDeleteCluster XAmzTarget { get; init; }
}
