using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteHapg>))]
public sealed class XAmzTargetDeleteHapg : OpenStringEnum<XAmzTargetDeleteHapg>
{
    private XAmzTargetDeleteHapg(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteHapg CloudHsmFrontendServiceDeleteHapg = new(
        "CloudHsmFrontendService.DeleteHapg");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceDeleteHapg, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceDeleteHapg => onCloudHsmFrontendServiceDeleteHapg(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceDeleteHapg, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceDeleteHapg) onCloudHsmFrontendServiceDeleteHapg();
        else otherwise(Value);
    }
}
