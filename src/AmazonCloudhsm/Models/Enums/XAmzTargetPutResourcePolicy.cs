using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutResourcePolicy>))]
public sealed class XAmzTargetPutResourcePolicy : OpenStringEnum<XAmzTargetPutResourcePolicy>
{
    private XAmzTargetPutResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutResourcePolicy BaldrApiServicePutResourcePolicy = new(
        "BaldrApiService.PutResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServicePutResourcePolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServicePutResourcePolicy => onBaldrApiServicePutResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServicePutResourcePolicy, Action<string> otherwise)
    {
        if (this == BaldrApiServicePutResourcePolicy) onBaldrApiServicePutResourcePolicy();
        else otherwise(Value);
    }
}
