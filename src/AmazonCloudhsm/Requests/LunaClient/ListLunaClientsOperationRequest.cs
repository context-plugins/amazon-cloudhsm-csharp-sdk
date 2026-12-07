using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Requests.LunaClient;

/// <summary>
/// The inputs of the ListLunaClients operation.
/// </summary>
public sealed record ListLunaClientsOperationRequest
{
    public required XAmzTargetListLunaClients XAmzTarget { get; init; }
}
