using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetConfig>))]
public sealed class XAmzTargetGetConfig : OpenStringEnum<XAmzTargetGetConfig>
{
    private XAmzTargetGetConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetConfig CloudHsmFrontendServiceGetConfig = new(
        "CloudHsmFrontendService.GetConfig");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceGetConfig, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceGetConfig => onCloudHsmFrontendServiceGetConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceGetConfig, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceGetConfig) onCloudHsmFrontendServiceGetConfig();
        else otherwise(Value);
    }
}
