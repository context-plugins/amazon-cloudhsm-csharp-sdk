using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record DeleteHsmRequest
{
    /// <summary>
    /// The ARN of the HSM to delete.
    /// </summary>
    [JsonPropertyName("HsmArn")]
    public required string HsmArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
