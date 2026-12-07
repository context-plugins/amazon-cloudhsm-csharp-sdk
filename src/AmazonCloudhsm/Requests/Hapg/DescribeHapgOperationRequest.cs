using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Hapg;

/// <summary>
/// The inputs of the DescribeHapg operation.
/// </summary>
public sealed record DescribeHapgOperationRequest
{
    public required XAmzTargetDescribeHapg XAmzTarget { get; init; }
}
