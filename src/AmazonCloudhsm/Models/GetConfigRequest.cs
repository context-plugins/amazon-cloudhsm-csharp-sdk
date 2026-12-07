using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Extensions;
using AmazonCloudhsm.Core.Models;
using AmazonCloudhsm.Models.Enums;

namespace AmazonCloudhsm.Models;

public record GetConfigRequest
{
    /// <summary>
    /// The ARN of the client.
    /// </summary>
    [JsonPropertyName("ClientArn")]
    public required string ClientArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client version.
    /// </summary>
    [JsonPropertyName("ClientVersion")]
    public required ClientVersion ClientVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of ARNs that identify the high-availability partition groups that are associated with the client.
    /// </summary>
    [JsonPropertyName("HapgList")]
    public required IReadOnlyList<string> HapgList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetConfigRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientArn.ValueEquals(other.ClientArn)
            && ClientVersion.ValueEquals(other.ClientVersion)
            && HapgList.ValueEquals(other.HapgList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientArn);
        hash.AddValue(ClientVersion);
        hash.AddValue(HapgList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
