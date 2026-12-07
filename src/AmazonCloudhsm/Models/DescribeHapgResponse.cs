using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Extensions;
using AmazonCloudhsm.Core.Models;
using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Models;

public record DescribeHapgResponse
{
    /// <summary>
    /// The ARN of the high-availability partition group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HapgArn")]
    public string? HapgArn { get; init; }

    /// <summary>
    /// The serial number of the high-availability partition group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HapgSerial")]
    public string? HapgSerial { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmsLastActionFailed")]
    public IReadOnlyList<string>? HsmsLastActionFailed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmsPendingDeletion")]
    public IReadOnlyList<string>? HsmsPendingDeletion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmsPendingRegistration")]
    public IReadOnlyList<string>? HsmsPendingRegistration { get; init; }

    /// <summary>
    /// The label for the high-availability partition group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Label")]
    public string? Label { get; init; }

    /// <summary>
    /// The date and time the high-availability partition group was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTimestamp")]
    public string? LastModifiedTimestamp { get; init; }

    /// <summary>
    /// The list of partition serial numbers that belong to the high-availability partition group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionSerialList")]
    public IReadOnlyList<string>? PartitionSerialList { get; init; }

    /// <summary>
    /// The state of the high-availability partition group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonCloudHsmHapgApi? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeHapgResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HapgArn.ValueEquals(other.HapgArn)
            && HapgSerial.ValueEquals(other.HapgSerial)
            && HsmsLastActionFailed.ValueEquals(other.HsmsLastActionFailed)
            && HsmsPendingDeletion.ValueEquals(other.HsmsPendingDeletion)
            && HsmsPendingRegistration.ValueEquals(other.HsmsPendingRegistration)
            && Label.ValueEquals(other.Label)
            && LastModifiedTimestamp.ValueEquals(other.LastModifiedTimestamp)
            && PartitionSerialList.ValueEquals(other.PartitionSerialList)
            && State.ValueEquals(other.State)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HapgArn);
        hash.AddValue(HapgSerial);
        hash.AddValue(HsmsLastActionFailed);
        hash.AddValue(HsmsPendingDeletion);
        hash.AddValue(HsmsPendingRegistration);
        hash.AddValue(Label);
        hash.AddValue(LastModifiedTimestamp);
        hash.AddValue(PartitionSerialList);
        hash.AddValue(State);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
