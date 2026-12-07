using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record ModifyClusterRequest
{
    /// <summary>
    /// The desired HSM type of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmType")]
    public string? HsmType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPolicy")]
    public BackupRetentionPolicy? BackupRetentionPolicy { get; init; }

    /// <summary>
    /// The identifier (ID) of the cluster that you want to modify. To find the cluster ID, use DescribeClusters.
    /// </summary>
    [JsonPropertyName("ClusterId")]
    public required string ClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
