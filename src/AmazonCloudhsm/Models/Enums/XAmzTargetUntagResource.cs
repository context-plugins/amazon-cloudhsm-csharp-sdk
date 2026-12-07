using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource BaldrApiServiceUntagResource = new("BaldrApiService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceUntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceUntagResource => onBaldrApiServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceUntagResource, Action<string> otherwise)
    {
        if (this == BaldrApiServiceUntagResource) onBaldrApiServiceUntagResource();
        else otherwise(Value);
    }
}
