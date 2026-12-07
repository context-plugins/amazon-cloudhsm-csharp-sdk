using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record PutResourcePolicyResponse
{
    /// <summary>
    /// Amazon Resource Name (ARN) of the resource to which a policy is attached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The policy attached to a resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Policy")]
    public string? Policy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
