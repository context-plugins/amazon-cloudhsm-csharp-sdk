using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLunaClient>))]
public sealed class XAmzTargetDeleteLunaClient : OpenStringEnum<XAmzTargetDeleteLunaClient>
{
    private XAmzTargetDeleteLunaClient(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLunaClient CloudHsmFrontendServiceDeleteLunaClient = new(
        "CloudHsmFrontendService.DeleteLunaClient");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceDeleteLunaClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceDeleteLunaClient => onCloudHsmFrontendServiceDeleteLunaClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceDeleteLunaClient, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceDeleteLunaClient) onCloudHsmFrontendServiceDeleteLunaClient();
        else otherwise(Value);
    }
}
