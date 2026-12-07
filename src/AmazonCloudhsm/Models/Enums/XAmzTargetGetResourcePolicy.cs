using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetResourcePolicy>))]
public sealed class XAmzTargetGetResourcePolicy : OpenStringEnum<XAmzTargetGetResourcePolicy>
{
    private XAmzTargetGetResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetResourcePolicy BaldrApiServiceGetResourcePolicy = new(
        "BaldrApiService.GetResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceGetResourcePolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceGetResourcePolicy => onBaldrApiServiceGetResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceGetResourcePolicy, Action<string> otherwise)
    {
        if (this == BaldrApiServiceGetResourcePolicy) onBaldrApiServiceGetResourcePolicy();
        else otherwise(Value);
    }
}
