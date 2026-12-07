using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyCluster>))]
public sealed class XAmzTargetModifyCluster : OpenStringEnum<XAmzTargetModifyCluster>
{
    private XAmzTargetModifyCluster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyCluster BaldrApiServiceModifyCluster = new("BaldrApiService.ModifyCluster");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceModifyCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceModifyCluster => onBaldrApiServiceModifyCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceModifyCluster, Action<string> otherwise)
    {
        if (this == BaldrApiServiceModifyCluster) onBaldrApiServiceModifyCluster();
        else otherwise(Value);
    }
}
