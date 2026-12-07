using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInitializeCluster>))]
public sealed class XAmzTargetInitializeCluster : OpenStringEnum<XAmzTargetInitializeCluster>
{
    private XAmzTargetInitializeCluster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInitializeCluster BaldrApiServiceInitializeCluster = new(
        "BaldrApiService.InitializeCluster");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceInitializeCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceInitializeCluster => onBaldrApiServiceInitializeCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceInitializeCluster, Action<string> otherwise)
    {
        if (this == BaldrApiServiceInitializeCluster) onBaldrApiServiceInitializeCluster();
        else otherwise(Value);
    }
}
