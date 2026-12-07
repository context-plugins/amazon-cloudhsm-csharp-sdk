using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource BaldrApiServiceTagResource = new("BaldrApiService.TagResource");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceTagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceTagResource => onBaldrApiServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceTagResource, Action<string> otherwise)
    {
        if (this == BaldrApiServiceTagResource) onBaldrApiServiceTagResource();
        else otherwise(Value);
    }
}
