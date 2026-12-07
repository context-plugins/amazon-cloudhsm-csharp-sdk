using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Hapg;

/// <summary>
/// The inputs of the DeleteHapg operation.
/// </summary>
public sealed record DeleteHapgOperationRequest
{
    public required XAmzTargetDeleteHapg XAmzTarget { get; init; }
}
