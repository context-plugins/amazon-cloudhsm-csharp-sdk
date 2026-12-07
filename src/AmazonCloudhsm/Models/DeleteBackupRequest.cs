using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record DeleteBackupRequest
{
    /// <summary>
    /// The ID of the backup to be deleted. To find the ID of a backup, use the DescribeBackups operation.
    /// </summary>
    [JsonPropertyName("BackupId")]
    public required string BackupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
