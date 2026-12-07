using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record ModifyBackupAttributesRequest
{
    /// <summary>
    /// The identifier (ID) of the backup to modify. To find the ID of a backup, use the DescribeBackups operation.
    /// </summary>
    [JsonPropertyName("BackupId")]
    public required string BackupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the service should exempt a backup from the retention policy for the cluster. True exempts a backup from the retention policy. False means the service applies the backup retention policy defined at the cluster.
    /// </summary>
    [JsonPropertyName("NeverExpires")]
    public required bool NeverExpires { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
