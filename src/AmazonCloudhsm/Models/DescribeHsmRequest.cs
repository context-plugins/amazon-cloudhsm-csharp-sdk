using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record DescribeHsmRequest
{
    /// <summary>
    /// The ARN of the HSM. Either the HsmArn or the SerialNumber parameter must be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmArn")]
    public string? HsmArn { get; init; }

    /// <summary>
    /// The serial number of the HSM. Either the HsmArn or the HsmSerialNumber parameter must be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmSerialNumber")]
    public string? HsmSerialNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
