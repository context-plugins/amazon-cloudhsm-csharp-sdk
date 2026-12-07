using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Extensions;
using AmazonCloudhsm.Core.Models;
using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Models;

public record CreateClusterRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPolicy")]
    public BackupRetentionPolicy? BackupRetentionPolicy { get; init; }

    /// <summary>
    /// The type of HSM to use in the cluster. The allowed values are hsm1.medium and hsm2m.medium.
    /// </summary>
    [JsonPropertyName("HsmType")]
    public required string HsmType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier (ID) or the Amazon Resource Name (ARN) of the cluster backup to restore. Use this value to restore the cluster from a backup instead of creating a new cluster. To find the backup ID or ARN, use DescribeBackups. If using a backup in another account, the full ARN must be supplied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceBackupId")]
    public string? SourceBackupId { get; init; }

    /// <summary>
    /// The identifiers (IDs) of the subnets where you are creating the cluster. You must specify at least one subnet. If you specify multiple subnets, they must meet the following criteria: All subnets must be in the same virtual private cloud (VPC). You can specify only one subnet per Availability Zone.
    /// </summary>
    [JsonPropertyName("SubnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The NetworkType to create a cluster with. The allowed values are IPV4 and DUALSTACK.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkTypeCreateClusterRequest? NetworkType { get; init; }

    /// <summary>
    /// Tags to apply to the CloudHSM cluster during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagList")]
    public IReadOnlyList<Tag>? TagList { get; init; }

    /// <summary>
    /// The mode to use in the cluster. The allowed values are FIPS and NON_FIPS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mode")]
    public ModeCreateClusterRequest? Mode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateClusterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BackupRetentionPolicy.ValueEquals(other.BackupRetentionPolicy)
            && HsmType.ValueEquals(other.HsmType)
            && SourceBackupId.ValueEquals(other.SourceBackupId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && NetworkType.ValueEquals(other.NetworkType)
            && TagList.ValueEquals(other.TagList)
            && Mode.ValueEquals(other.Mode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BackupRetentionPolicy);
        hash.AddValue(HsmType);
        hash.AddValue(SourceBackupId);
        hash.AddValue(SubnetIds);
        hash.AddValue(NetworkType);
        hash.AddValue(TagList);
        hash.AddValue(Mode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
