using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Extensions;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record CopyBackupToRegionRequest
{
    /// <summary>
    /// The AWS region that will contain your copied CloudHSM cluster backup.
    /// </summary>
    [JsonPropertyName("DestinationRegion")]
    public required string DestinationRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the backup that will be copied to the destination region.
    /// </summary>
    [JsonPropertyName("BackupId")]
    public required string BackupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tags to apply to the destination backup during creation. If you specify tags, only these tags will be applied to the destination backup. If you do not specify tags, the service copies tags from the source backup to the destination backup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagList")]
    public IReadOnlyList<Tag>? TagList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CopyBackupToRegionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationRegion.ValueEquals(other.DestinationRegion)
            && BackupId.ValueEquals(other.BackupId)
            && TagList.ValueEquals(other.TagList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationRegion);
        hash.AddValue(BackupId);
        hash.AddValue(TagList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
