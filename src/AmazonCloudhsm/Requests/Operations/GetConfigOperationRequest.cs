using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Operations;

/// <summary>
/// The inputs of the GetConfig operation.
/// </summary>
public sealed record GetConfigOperationRequest
{
    public required XAmzTargetGetConfig XAmzTarget { get; init; }
}
