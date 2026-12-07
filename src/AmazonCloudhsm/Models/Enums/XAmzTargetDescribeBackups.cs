using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeBackups>))]
public sealed class XAmzTargetDescribeBackups : OpenStringEnum<XAmzTargetDescribeBackups>
{
    private XAmzTargetDescribeBackups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeBackups BaldrApiServiceDescribeBackups = new(
        "BaldrApiService.DescribeBackups");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceDescribeBackups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceDescribeBackups => onBaldrApiServiceDescribeBackups(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceDescribeBackups, Action<string> otherwise)
    {
        if (this == BaldrApiServiceDescribeBackups) onBaldrApiServiceDescribeBackups();
        else otherwise(Value);
    }
}
