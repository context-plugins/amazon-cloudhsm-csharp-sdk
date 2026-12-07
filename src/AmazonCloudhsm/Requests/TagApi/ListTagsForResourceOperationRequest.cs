using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.TagApi;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceOperationRequest
{
    public required XAmzTargetListTagsForResource XAmzTarget { get; init; }
}
