using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The NetworkType to create a cluster with. The allowed values are IPV4 and DUALSTACK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkTypeCreateClusterRequest>))]
public sealed class NetworkTypeCreateClusterRequest : OpenStringEnum<NetworkTypeCreateClusterRequest>
{
    private NetworkTypeCreateClusterRequest(string value) : base(value)
    {
    }

    public static readonly NetworkTypeCreateClusterRequest Ipv4 = new("IPV4");

    public static readonly NetworkTypeCreateClusterRequest Dualstack = new("DUALSTACK");

    public TResult Match<TResult>(Func<TResult> onIpv4, Func<TResult> onDualstack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Dualstack => onDualstack(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onDualstack, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Dualstack) onDualstack();
        else otherwise(Value);
    }
}
