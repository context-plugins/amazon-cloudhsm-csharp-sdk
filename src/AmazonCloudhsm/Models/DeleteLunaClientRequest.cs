using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record DeleteLunaClientRequest
{
    /// <summary>
    /// The ARN of the client to delete.
    /// </summary>
    [JsonPropertyName("ClientArn")]
    public required string ClientArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
