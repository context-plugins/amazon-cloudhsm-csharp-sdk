using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeHapg>))]
public sealed class XAmzTargetDescribeHapg : OpenStringEnum<XAmzTargetDescribeHapg>
{
    private XAmzTargetDescribeHapg(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeHapg CloudHsmFrontendServiceDescribeHapg = new(
        "CloudHsmFrontendService.DescribeHapg");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceDescribeHapg,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceDescribeHapg => onCloudHsmFrontendServiceDescribeHapg(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceDescribeHapg, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceDescribeHapg) onCloudHsmFrontendServiceDescribeHapg();
        else otherwise(Value);
    }
}
