using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCluster>))]
public sealed class XAmzTargetDeleteCluster : OpenStringEnum<XAmzTargetDeleteCluster>
{
    private XAmzTargetDeleteCluster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCluster BaldrApiServiceDeleteCluster = new("BaldrApiService.DeleteCluster");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceDeleteCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceDeleteCluster => onBaldrApiServiceDeleteCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceDeleteCluster, Action<string> otherwise)
    {
        if (this == BaldrApiServiceDeleteCluster) onBaldrApiServiceDeleteCluster();
        else otherwise(Value);
    }
}
