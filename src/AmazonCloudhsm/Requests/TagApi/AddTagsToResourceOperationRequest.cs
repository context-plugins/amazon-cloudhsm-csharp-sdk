using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.TagApi;

/// <summary>
/// The inputs of the AddTagsToResource operation.
/// </summary>
public sealed record AddTagsToResourceOperationRequest
{
    public required XAmzTargetAmazonCloudHsmTagApi XAmzTarget { get; init; }
}
