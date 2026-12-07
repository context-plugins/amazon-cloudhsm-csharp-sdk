using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.ClusterApi;

/// <summary>
/// The inputs of the ModifyCluster operation.
/// </summary>
public sealed record ModifyClusterOperationRequest
{
    public required XAmzTargetModifyCluster XAmzTarget { get; init; }
}
