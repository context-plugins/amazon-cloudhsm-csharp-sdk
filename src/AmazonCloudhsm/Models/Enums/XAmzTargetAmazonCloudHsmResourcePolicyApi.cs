using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudHsmResourcePolicyApi>))]
public sealed class XAmzTargetAmazonCloudHsmResourcePolicyApi : OpenStringEnum<XAmzTargetAmazonCloudHsmResourcePolicyApi>
{
    private XAmzTargetAmazonCloudHsmResourcePolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudHsmResourcePolicyApi BaldrApiServiceDeleteResourcePolicy = new(
        "BaldrApiService.DeleteResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceDeleteResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceDeleteResourcePolicy => onBaldrApiServiceDeleteResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceDeleteResourcePolicy, Action<string> otherwise)
    {
        if (this == BaldrApiServiceDeleteResourcePolicy) onBaldrApiServiceDeleteResourcePolicy();
        else otherwise(Value);
    }
}
