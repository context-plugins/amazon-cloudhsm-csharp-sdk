using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record GetConfigResponse
{
    /// <summary>
    /// The type of credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigType")]
    public string? ConfigType { get; init; }

    /// <summary>
    /// The chrystoki.conf configuration file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigFile")]
    public string? ConfigFile { get; init; }

    /// <summary>
    /// The certificate file containing the server.pem files of the HSMs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigCred")]
    public string? ConfigCred { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
