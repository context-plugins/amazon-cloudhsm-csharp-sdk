using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Hapg;

/// <summary>
/// The inputs of the ListHapgs operation.
/// </summary>
public sealed record ListHapgsOperationRequest
{
    public required XAmzTargetListHapgs XAmzTarget { get; init; }
}
