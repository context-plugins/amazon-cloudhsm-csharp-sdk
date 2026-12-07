using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudHsmClusterApi>))]
public sealed class XAmzTargetAmazonCloudHsmClusterApi : OpenStringEnum<XAmzTargetAmazonCloudHsmClusterApi>
{
    private XAmzTargetAmazonCloudHsmClusterApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudHsmClusterApi BaldrApiServiceCreateCluster = new(
        "BaldrApiService.CreateCluster");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceCreateCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceCreateCluster => onBaldrApiServiceCreateCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceCreateCluster, Action<string> otherwise)
    {
        if (this == BaldrApiServiceCreateCluster) onBaldrApiServiceCreateCluster();
        else otherwise(Value);
    }
}
