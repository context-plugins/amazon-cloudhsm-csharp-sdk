using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeClusters>))]
public sealed class XAmzTargetDescribeClusters : OpenStringEnum<XAmzTargetDescribeClusters>
{
    private XAmzTargetDescribeClusters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeClusters BaldrApiServiceDescribeClusters = new(
        "BaldrApiService.DescribeClusters");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceDescribeClusters, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceDescribeClusters => onBaldrApiServiceDescribeClusters(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceDescribeClusters, Action<string> otherwise)
    {
        if (this == BaldrApiServiceDescribeClusters) onBaldrApiServiceDescribeClusters();
        else otherwise(Value);
    }
}
