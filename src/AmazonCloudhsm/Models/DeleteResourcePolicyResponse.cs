using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record DeleteResourcePolicyResponse
{
    /// <summary>
    /// Amazon Resource Name (ARN) of the resource from which the policy was deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The policy previously attached to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Policy")]
    public string? Policy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
