using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudHsmHapgApi>))]
public sealed class XAmzTargetAmazonCloudHsmHapgApi : OpenStringEnum<XAmzTargetAmazonCloudHsmHapgApi>
{
    private XAmzTargetAmazonCloudHsmHapgApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudHsmHapgApi CloudHsmFrontendServiceCreateHapg = new(
        "CloudHsmFrontendService.CreateHapg");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceCreateHapg, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceCreateHapg => onCloudHsmFrontendServiceCreateHapg(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceCreateHapg, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceCreateHapg) onCloudHsmFrontendServiceCreateHapg();
        else otherwise(Value);
    }
}
