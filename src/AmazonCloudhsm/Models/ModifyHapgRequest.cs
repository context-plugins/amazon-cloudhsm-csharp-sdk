using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Extensions;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record ModifyHapgRequest
{
    /// <summary>
    /// The ARN of the high-availability partition group to modify.
    /// </summary>
    [JsonPropertyName("HapgArn")]
    public required string HapgArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new label for the high-availability partition group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Label")]
    public string? Label { get; init; }

    /// <summary>
    /// The list of partition serial numbers to make members of the high-availability partition group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionSerialList")]
    public IReadOnlyList<string>? PartitionSerialList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyHapgRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HapgArn.ValueEquals(other.HapgArn)
            && Label.ValueEquals(other.Label)
            && PartitionSerialList.ValueEquals(other.PartitionSerialList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HapgArn);
        hash.AddValue(Label);
        hash.AddValue(PartitionSerialList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
