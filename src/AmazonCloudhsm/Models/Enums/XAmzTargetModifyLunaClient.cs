using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyLunaClient>))]
public sealed class XAmzTargetModifyLunaClient : OpenStringEnum<XAmzTargetModifyLunaClient>
{
    private XAmzTargetModifyLunaClient(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyLunaClient CloudHsmFrontendServiceModifyLunaClient = new(
        "CloudHsmFrontendService.ModifyLunaClient");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceModifyLunaClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceModifyLunaClient => onCloudHsmFrontendServiceModifyLunaClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceModifyLunaClient, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceModifyLunaClient) onCloudHsmFrontendServiceModifyLunaClient();
        else otherwise(Value);
    }
}
