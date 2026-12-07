using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.HsmApi;

/// <summary>
/// The inputs of the CreateHsm operation.
/// </summary>
public sealed record CreateHsmOperationRequest
{
    public required XAmzTargetAmazonCloudHsmHsmApi XAmzTarget { get; init; }
}
