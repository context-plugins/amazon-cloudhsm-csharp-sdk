using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record CreateLunaClientRequest
{
    /// <summary>
    /// The label for the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Label")]
    public string? Label { get; init; }

    /// <summary>
    /// The contents of a Base64-Encoded X.509 v3 certificate to be installed on the HSMs used by this client.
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
