using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record ModifyLunaClientResponse
{
    /// <summary>
    /// The ARN of the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientArn")]
    public string? ClientArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
