using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListHapgs>))]
public sealed class XAmzTargetListHapgs : OpenStringEnum<XAmzTargetListHapgs>
{
    private XAmzTargetListHapgs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListHapgs CloudHsmFrontendServiceListHapgs = new(
        "CloudHsmFrontendService.ListHapgs");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceListHapgs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceListHapgs => onCloudHsmFrontendServiceListHapgs(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceListHapgs, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceListHapgs) onCloudHsmFrontendServiceListHapgs();
        else otherwise(Value);
    }
}
