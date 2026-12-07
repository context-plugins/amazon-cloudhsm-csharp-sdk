using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAvailableZones>))]
public sealed class XAmzTargetListAvailableZones : OpenStringEnum<XAmzTargetListAvailableZones>
{
    private XAmzTargetListAvailableZones(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAvailableZones CloudHsmFrontendServiceListAvailableZones = new(
        "CloudHsmFrontendService.ListAvailableZones");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceListAvailableZones,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceListAvailableZones => onCloudHsmFrontendServiceListAvailableZones(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceListAvailableZones, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceListAvailableZones) onCloudHsmFrontendServiceListAvailableZones();
        else otherwise(Value);
    }
}
