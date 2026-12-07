using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Extensions;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record ListHapgsResponse
{
    /// <summary>
    /// The list of high-availability partition groups.
    /// </summary>
    [JsonPropertyName("HapgList")]
    public required IReadOnlyList<string> HapgList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If not null, more results are available. Pass this value to ListHapgs to retrieve the next set of items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListHapgsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HapgList.ValueEquals(other.HapgList)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HapgList);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
