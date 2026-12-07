using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTags>))]
public sealed class XAmzTargetListTags : OpenStringEnum<XAmzTargetListTags>
{
    private XAmzTargetListTags(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTags BaldrApiServiceListTags = new("BaldrApiService.ListTags");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceListTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceListTags => onBaldrApiServiceListTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceListTags, Action<string> otherwise)
    {
        if (this == BaldrApiServiceListTags) onBaldrApiServiceListTags();
        else otherwise(Value);
    }
}
