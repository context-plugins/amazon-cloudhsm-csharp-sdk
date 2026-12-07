using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record ModifyClusterResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cluster")]
    public Cluster? Cluster { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
