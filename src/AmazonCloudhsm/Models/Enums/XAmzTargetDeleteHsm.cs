using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteHsm>))]
public sealed class XAmzTargetDeleteHsm : OpenStringEnum<XAmzTargetDeleteHsm>
{
    private XAmzTargetDeleteHsm(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteHsm CloudHsmFrontendServiceDeleteHsm = new(
        "CloudHsmFrontendService.DeleteHsm");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceDeleteHsm, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceDeleteHsm => onCloudHsmFrontendServiceDeleteHsm(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceDeleteHsm, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceDeleteHsm) onCloudHsmFrontendServiceDeleteHsm();
        else otherwise(Value);
    }
}
