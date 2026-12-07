using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record DeleteHapgRequest
{
    /// <summary>
    /// The ARN of the high-availability partition group to delete.
    /// </summary>
    [JsonPropertyName("HapgArn")]
    public required string HapgArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
