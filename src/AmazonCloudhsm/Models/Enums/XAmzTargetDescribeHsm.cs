using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeHsm>))]
public sealed class XAmzTargetDescribeHsm : OpenStringEnum<XAmzTargetDescribeHsm>
{
    private XAmzTargetDescribeHsm(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeHsm CloudHsmFrontendServiceDescribeHsm = new(
        "CloudHsmFrontendService.DescribeHsm");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceDescribeHsm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceDescribeHsm => onCloudHsmFrontendServiceDescribeHsm(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceDescribeHsm, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceDescribeHsm) onCloudHsmFrontendServiceDescribeHsm();
        else otherwise(Value);
    }
}
