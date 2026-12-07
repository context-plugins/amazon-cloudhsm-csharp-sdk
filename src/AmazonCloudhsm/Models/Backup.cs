using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Extensions;
using AmazonCloudhsm.Core.Models;
using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Models;

public record Backup
{
    /// <summary>
    /// The identifier (ID) of the backup.
    /// </summary>
    [JsonPropertyName("BackupId")]
    public required string BackupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the backup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupArn")]
    public string? BackupArn { get; init; }

    /// <summary>
    /// The state of the backup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupState")]
    public BackupState? BackupState { get; init; }

    /// <summary>
    /// The identifier (ID) of the cluster that was backed up.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterId")]
    public string? ClusterId { get; init; }

    /// <summary>
    /// The date and time when the backup was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTimestamp")]
    public DateTimeOffset? CreateTimestamp { get; init; }

    /// <summary>
    /// The date and time when the backup was copied from a source backup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTimestamp")]
    public DateTimeOffset? CopyTimestamp { get; init; }

    /// <summary>
    /// Specifies whether the service should exempt a backup from the retention policy for the cluster. True exempts a backup from the retention policy. False means the service applies the backup retention policy defined at the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NeverExpires")]
    public bool? NeverExpires { get; init; }

    /// <summary>
    /// The AWS Region that contains the source backup from which the new backup was copied.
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

    /// <summary>
    /// The date and time when the backup will be permanently deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteTimestamp")]
    public DateTimeOffset? DeleteTimestamp { get; init; }

    /// <summary>
    /// The list of tags for the backup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagList")]
    public IReadOnlyList<Tag>? TagList { get; init; }

    /// <summary>
    /// The HSM type used to create the backup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmType")]
    public string? HsmType { get; init; }

    /// <summary>
    /// The mode of the cluster that was backed up.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mode")]
    public Mode? Mode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Backup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BackupId.ValueEquals(other.BackupId)
            && BackupArn.ValueEquals(other.BackupArn)
            && BackupState.ValueEquals(other.BackupState)
            && ClusterId.ValueEquals(other.ClusterId)
            && CreateTimestamp.ValueEquals(other.CreateTimestamp)
            && CopyTimestamp.ValueEquals(other.CopyTimestamp)
            && NeverExpires.ValueEquals(other.NeverExpires)
            && SourceRegion.ValueEquals(other.SourceRegion)
            && SourceBackup.ValueEquals(other.SourceBackup)
            && SourceCluster.ValueEquals(other.SourceCluster)
            && DeleteTimestamp.ValueEquals(other.DeleteTimestamp)
            && TagList.ValueEquals(other.TagList)
            && HsmType.ValueEquals(other.HsmType)
            && Mode.ValueEquals(other.Mode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BackupId);
        hash.AddValue(BackupArn);
        hash.AddValue(BackupState);
        hash.AddValue(ClusterId);
        hash.AddValue(CreateTimestamp);
        hash.AddValue(CopyTimestamp);
        hash.AddValue(NeverExpires);
        hash.AddValue(SourceRegion);
        hash.AddValue(SourceBackup);
        hash.AddValue(SourceCluster);
        hash.AddValue(DeleteTimestamp);
        hash.AddValue(TagList);
        hash.AddValue(HsmType);
        hash.AddValue(Mode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
