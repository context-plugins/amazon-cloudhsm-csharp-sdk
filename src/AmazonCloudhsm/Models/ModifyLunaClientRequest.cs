using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record ModifyLunaClientRequest
{
    /// <summary>
    /// The ARN of the client.
    /// </summary>
    [JsonPropertyName("ClientArn")]
    public required string ClientArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new certificate for the client.
    /// </summary>
    [JsonPropertyName("Certificate")]
    public required string Certificate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
