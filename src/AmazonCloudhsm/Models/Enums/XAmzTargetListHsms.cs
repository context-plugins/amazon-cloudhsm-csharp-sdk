using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListHsms>))]
public sealed class XAmzTargetListHsms : OpenStringEnum<XAmzTargetListHsms>
{
    private XAmzTargetListHsms(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListHsms CloudHsmFrontendServiceListHsms = new("CloudHsmFrontendService.ListHsms");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceListHsms, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceListHsms => onCloudHsmFrontendServiceListHsms(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceListHsms, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceListHsms) onCloudHsmFrontendServiceListHsms();
        else otherwise(Value);
    }
}
