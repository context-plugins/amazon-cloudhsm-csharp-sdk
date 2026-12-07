using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.HsmApi;

/// <summary>
/// The inputs of the ListHsms operation.
/// </summary>
public sealed record ListHsmsOperationRequest
{
    public required XAmzTargetListHsms XAmzTarget { get; init; }
}
