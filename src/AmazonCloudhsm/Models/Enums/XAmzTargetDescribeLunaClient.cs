using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLunaClient>))]
public sealed class XAmzTargetDescribeLunaClient : OpenStringEnum<XAmzTargetDescribeLunaClient>
{
    private XAmzTargetDescribeLunaClient(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLunaClient CloudHsmFrontendServiceDescribeLunaClient = new(
        "CloudHsmFrontendService.DescribeLunaClient");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceDescribeLunaClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceDescribeLunaClient => onCloudHsmFrontendServiceDescribeLunaClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceDescribeLunaClient, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceDescribeLunaClient) onCloudHsmFrontendServiceDescribeLunaClient();
        else otherwise(Value);
    }
}
