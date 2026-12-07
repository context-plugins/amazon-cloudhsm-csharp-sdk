using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLunaClients>))]
public sealed class XAmzTargetListLunaClients : OpenStringEnum<XAmzTargetListLunaClients>
{
    private XAmzTargetListLunaClients(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLunaClients CloudHsmFrontendServiceListLunaClients = new(
        "CloudHsmFrontendService.ListLunaClients");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceListLunaClients,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceListLunaClients => onCloudHsmFrontendServiceListLunaClients(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceListLunaClients, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceListLunaClients) onCloudHsmFrontendServiceListLunaClients();
        else otherwise(Value);
    }
}
