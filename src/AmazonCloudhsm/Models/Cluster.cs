using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Extensions;
using AmazonCloudhsm.Core.Models;
using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Models;

public record Cluster
{
    /// <summary>
    /// The cluster's backup policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupPolicy")]
    public BackupPolicy? BackupPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPolicy")]
    public BackupRetentionPolicy? BackupRetentionPolicy { get; init; }

    /// <summary>
    /// The cluster's identifier (ID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterId")]
    public string? ClusterId { get; init; }

    /// <summary>
    /// The date and time when the cluster was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTimestamp")]
    public DateTimeOffset? CreateTimestamp { get; init; }

    /// <summary>
    /// Contains information about the HSMs in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hsms")]
    public IReadOnlyList<Hsm>? Hsms { get; init; }

    /// <summary>
    /// The type of HSM that the cluster contains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmType")]
    public string? HsmType { get; init; }

    /// <summary>
    /// The timestamp until when the cluster can be rolled back to its original HSM type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmTypeRollbackExpiration")]
    public DateTimeOffset? HsmTypeRollbackExpiration { get; init; }

    /// <summary>
    /// The default password for the cluster's Pre-Crypto Officer (PRECO) user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreCoPassword")]
    public string? PreCoPassword { get; init; }

    /// <summary>
    /// The identifier (ID) of the cluster's security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroup")]
    public string? SecurityGroup { get; init; }

    /// <summary>
    /// The identifier (ID) of the backup used to create the cluster. This value exists only when the cluster was created from a backup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceBackupId")]
    public string? SourceBackupId { get; init; }

    /// <summary>
    /// The cluster's state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateCluster? State { get; init; }

    /// <summary>
    /// A description of the cluster's state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    /// <summary>
    /// A map from availability zone to the cluster’s subnet in that availability zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetMapping")]
    public IReadOnlyDictionary<string, string>? SubnetMapping
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The identifier (ID) of the virtual private cloud (VPC) that contains the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The cluster's NetworkType can be IPv4 (the default) or DUALSTACK. The IPv4 NetworkType restricts communication between your application and the hardware security modules (HSMs) to the IPv4 protocol only. The DUALSTACK NetworkType enables communication over both IPv4 and IPv6 protocols. To use DUALSTACK, configure your virtual private cloud (VPC) and subnets to support both IPv4 and IPv6. This configuration involves adding IPv6 Classless Inter-Domain Routing (CIDR) blocks to the existing IPv4 CIDR blocks in your subnets. The NetworkType you choose affects the network addressing options for your
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkType? NetworkType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Certificates")]
    public Certificates? Certificates { get; init; }

    /// <summary>
    /// The list of tags for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagList")]
    public IReadOnlyList<Tag>? TagList { get; init; }

    /// <summary>
    /// The mode of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mode")]
    public ModeAmazonCloudHsmClusterApi? Mode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Cluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BackupPolicy.ValueEquals(other.BackupPolicy)
            && BackupRetentionPolicy.ValueEquals(other.BackupRetentionPolicy)
            && ClusterId.ValueEquals(other.ClusterId)
            && CreateTimestamp.ValueEquals(other.CreateTimestamp)
            && Hsms.ValueEquals(other.Hsms)
            && HsmType.ValueEquals(other.HsmType)
            && HsmTypeRollbackExpiration.ValueEquals(other.HsmTypeRollbackExpiration)
            && PreCoPassword.ValueEquals(other.PreCoPassword)
            && SecurityGroup.ValueEquals(other.SecurityGroup)
            && SourceBackupId.ValueEquals(other.SourceBackupId)
            && State.ValueEquals(other.State)
            && StateMessage.ValueEquals(other.StateMessage)
            && SubnetMapping.ValueEquals(other.SubnetMapping)
            && VpcId.ValueEquals(other.VpcId)
            && NetworkType.ValueEquals(other.NetworkType)
            && Certificates.ValueEquals(other.Certificates)
            && TagList.ValueEquals(other.TagList)
            && Mode.ValueEquals(other.Mode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BackupPolicy);
        hash.AddValue(BackupRetentionPolicy);
        hash.AddValue(ClusterId);
        hash.AddValue(CreateTimestamp);
        hash.AddValue(Hsms);
        hash.AddValue(HsmType);
        hash.AddValue(HsmTypeRollbackExpiration);
        hash.AddValue(PreCoPassword);
        hash.AddValue(SecurityGroup);
        hash.AddValue(SourceBackupId);
        hash.AddValue(State);
        hash.AddValue(StateMessage);
        hash.AddValue(SubnetMapping);
        hash.AddValue(VpcId);
        hash.AddValue(NetworkType);
        hash.AddValue(Certificates);
        hash.AddValue(TagList);
        hash.AddValue(Mode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
