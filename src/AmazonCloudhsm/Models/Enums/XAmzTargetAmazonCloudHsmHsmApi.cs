using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudHsmHsmApi>))]
public sealed class XAmzTargetAmazonCloudHsmHsmApi : OpenStringEnum<XAmzTargetAmazonCloudHsmHsmApi>
{
    private XAmzTargetAmazonCloudHsmHsmApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudHsmHsmApi CloudHsmFrontendServiceCreateHsm = new(
        "CloudHsmFrontendService.CreateHsm");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceCreateHsm, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceCreateHsm => onCloudHsmFrontendServiceCreateHsm(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceCreateHsm, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceCreateHsm) onCloudHsmFrontendServiceCreateHsm();
        else otherwise(Value);
    }
}
