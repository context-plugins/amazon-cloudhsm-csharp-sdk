using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudHsmLunaClientApi>))]
public sealed class XAmzTargetAmazonCloudHsmLunaClientApi : OpenStringEnum<XAmzTargetAmazonCloudHsmLunaClientApi>
{
    private XAmzTargetAmazonCloudHsmLunaClientApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudHsmLunaClientApi CloudHsmFrontendServiceCreateLunaClient = new(
        "CloudHsmFrontendService.CreateLunaClient");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceCreateLunaClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceCreateLunaClient => onCloudHsmFrontendServiceCreateLunaClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceCreateLunaClient, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceCreateLunaClient) onCloudHsmFrontendServiceCreateLunaClient();
        else otherwise(Value);
    }
}
