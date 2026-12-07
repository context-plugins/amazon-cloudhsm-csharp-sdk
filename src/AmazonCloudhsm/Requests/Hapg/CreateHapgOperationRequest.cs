using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Hapg;

/// <summary>
/// The inputs of the CreateHapg operation.
/// </summary>
public sealed record CreateHapgOperationRequest
{
    public required XAmzTargetAmazonCloudHsmHapgApi XAmzTarget { get; init; }
}
