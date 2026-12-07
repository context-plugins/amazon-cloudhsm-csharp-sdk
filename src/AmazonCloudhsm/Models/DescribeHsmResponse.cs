using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Extensions;
using AmazonCloudhsm.Core.Models;
using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Models;

public record DescribeHsmResponse
{
    /// <summary>
    /// The ARN of the HSM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmArn")]
    public string? HsmArn { get; init; }

    /// <summary>
    /// The status of the HSM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    /// <summary>
    /// Contains additional information about the status of the HSM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusDetails")]
    public string? StatusDetails { get; init; }

    /// <summary>
    /// The Availability Zone that the HSM is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The identifier of the elastic network interface (ENI) attached to the HSM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EniId")]
    public string? EniId { get; init; }

    /// <summary>
    /// The IP address assigned to the HSM's ENI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EniIp")]
    public string? EniIp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubscriptionType")]
    public SubscriptionType? SubscriptionType { get; init; }

    /// <summary>
    /// The subscription start date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubscriptionStartDate")]
    public string? SubscriptionStartDate { get; init; }

    /// <summary>
    /// The subscription end date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubscriptionEndDate")]
    public string? SubscriptionEndDate { get; init; }

    /// <summary>
    /// The identifier of the VPC that the HSM is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The identifier of the subnet that the HSM is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ARN of the IAM role assigned to the HSM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamRoleArn")]
    public string? IamRoleArn { get; init; }

    /// <summary>
    /// The serial number of the HSM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SerialNumber")]
    public string? SerialNumber { get; init; }

    /// <summary>
    /// The name of the HSM vendor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VendorName")]
    public string? VendorName { get; init; }

    /// <summary>
    /// The HSM model type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmType")]
    public string? HsmType { get; init; }

    /// <summary>
    /// The HSM software version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoftwareVersion")]
    public string? SoftwareVersion { get; init; }

    /// <summary>
    /// The public SSH key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SshPublicKey")]
    public string? SshPublicKey { get; init; }

    /// <summary>
    /// The date and time that the SSH key was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SshKeyLastUpdated")]
    public string? SshKeyLastUpdated { get; init; }

    /// <summary>
    /// The URI of the certificate server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerCertUri")]
    public string? ServerCertUri { get; init; }

    /// <summary>
    /// The date and time that the server certificate was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerCertLastUpdated")]
    public string? ServerCertLastUpdated { get; init; }

    /// <summary>
    /// The list of partitions on the HSM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Partitions")]
    public IReadOnlyList<string>? Partitions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeHsmResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HsmArn.ValueEquals(other.HsmArn)
            && Status.ValueEquals(other.Status)
            && StatusDetails.ValueEquals(other.StatusDetails)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && EniId.ValueEquals(other.EniId)
            && EniIp.ValueEquals(other.EniIp)
            && SubscriptionType.ValueEquals(other.SubscriptionType)
            && SubscriptionStartDate.ValueEquals(other.SubscriptionStartDate)
            && SubscriptionEndDate.ValueEquals(other.SubscriptionEndDate)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetId.ValueEquals(other.SubnetId)
            && IamRoleArn.ValueEquals(other.IamRoleArn)
            && SerialNumber.ValueEquals(other.SerialNumber)
            && VendorName.ValueEquals(other.VendorName)
            && HsmType.ValueEquals(other.HsmType)
            && SoftwareVersion.ValueEquals(other.SoftwareVersion)
            && SshPublicKey.ValueEquals(other.SshPublicKey)
            && SshKeyLastUpdated.ValueEquals(other.SshKeyLastUpdated)
            && ServerCertUri.ValueEquals(other.ServerCertUri)
            && ServerCertLastUpdated.ValueEquals(other.ServerCertLastUpdated)
            && Partitions.ValueEquals(other.Partitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HsmArn);
        hash.AddValue(Status);
        hash.AddValue(StatusDetails);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(EniId);
        hash.AddValue(EniIp);
        hash.AddValue(SubscriptionType);
        hash.AddValue(SubscriptionStartDate);
        hash.AddValue(SubscriptionEndDate);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetId);
        hash.AddValue(IamRoleArn);
        hash.AddValue(SerialNumber);
        hash.AddValue(VendorName);
        hash.AddValue(HsmType);
        hash.AddValue(SoftwareVersion);
        hash.AddValue(SshPublicKey);
        hash.AddValue(SshKeyLastUpdated);
        hash.AddValue(ServerCertUri);
        hash.AddValue(ServerCertLastUpdated);
        hash.AddValue(Partitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
