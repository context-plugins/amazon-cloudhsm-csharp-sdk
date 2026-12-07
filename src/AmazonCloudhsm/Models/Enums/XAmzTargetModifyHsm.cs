using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyHsm>))]
public sealed class XAmzTargetModifyHsm : OpenStringEnum<XAmzTargetModifyHsm>
{
    private XAmzTargetModifyHsm(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyHsm CloudHsmFrontendServiceModifyHsm = new(
        "CloudHsmFrontendService.ModifyHsm");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceModifyHsm, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceModifyHsm => onCloudHsmFrontendServiceModifyHsm(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceModifyHsm, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceModifyHsm) onCloudHsmFrontendServiceModifyHsm();
        else otherwise(Value);
    }
}
