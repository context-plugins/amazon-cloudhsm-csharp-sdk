using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.HsmApi;

/// <summary>
/// The inputs of the DescribeHsm operation.
/// </summary>
public sealed record DescribeHsmOperationRequest
{
    public required XAmzTargetDescribeHsm XAmzTarget { get; init; }
}
