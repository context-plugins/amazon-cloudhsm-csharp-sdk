using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record CreateHsmResponse
{
    /// <summary>
    /// The ARN of the HSM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmArn")]
    public string? HsmArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
