using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.Operations;

/// <summary>
/// The inputs of the ListAvailableZones operation.
/// </summary>
public sealed record ListAvailableZonesRequest
{
    public required XAmzTargetListAvailableZones XAmzTarget { get; init; }
}
