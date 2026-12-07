using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.LunaClient;

/// <summary>
/// The inputs of the DescribeLunaClient operation.
/// </summary>
public sealed record DescribeLunaClientOperationRequest
{
    public required XAmzTargetDescribeLunaClient XAmzTarget { get; init; }
}
