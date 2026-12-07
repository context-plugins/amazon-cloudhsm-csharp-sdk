using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyHapg>))]
public sealed class XAmzTargetModifyHapg : OpenStringEnum<XAmzTargetModifyHapg>
{
    private XAmzTargetModifyHapg(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyHapg CloudHsmFrontendServiceModifyHapg = new(
        "CloudHsmFrontendService.ModifyHapg");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceModifyHapg, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceModifyHapg => onCloudHsmFrontendServiceModifyHapg(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceModifyHapg, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceModifyHapg) onCloudHsmFrontendServiceModifyHapg();
        else otherwise(Value);
    }
}
