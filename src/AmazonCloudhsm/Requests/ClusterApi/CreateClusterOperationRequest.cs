using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.ClusterApi;

/// <summary>
/// The inputs of the CreateCluster operation.
/// </summary>
public sealed record CreateClusterOperationRequest
{
    public required XAmzTargetAmazonCloudHsmClusterApi XAmzTarget { get; init; }
}
