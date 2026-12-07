using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.HsmApi;

/// <summary>
/// The inputs of the DeleteHsm operation.
/// </summary>
public sealed record DeleteHsmOperationRequest
{
    public required XAmzTargetDeleteHsm XAmzTarget { get; init; }
}
