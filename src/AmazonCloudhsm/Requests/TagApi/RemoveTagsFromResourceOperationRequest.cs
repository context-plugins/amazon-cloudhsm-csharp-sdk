using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.TagApi;

/// <summary>
/// The inputs of the RemoveTagsFromResource operation.
/// </summary>
public sealed record RemoveTagsFromResourceOperationRequest
{
    public required XAmzTargetRemoveTagsFromResource XAmzTarget { get; init; }
}
