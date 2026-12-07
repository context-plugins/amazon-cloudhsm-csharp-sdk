using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record DestinationBackup
{
    /// <summary>
    /// The date and time when both the source backup was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTimestamp")]
    public DateTimeOffset? CreateTimestamp { get; init; }

    /// <summary>
    /// The AWS region that contains the source backup from which the new backup was copied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceRegion")]
    public string? SourceRegion { get; init; }

    /// <summary>
    /// The identifier (ID) of the source backup from which the new backup was copied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceBackup")]
    public string? SourceBackup { get; init; }

    /// <summary>
    /// The identifier (ID) of the cluster containing the source backup from which the new backup was copied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCluster")]
    public string? SourceCluster { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
