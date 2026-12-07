using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudHsmOperationsApi>))]
public sealed class XAmzTargetAmazonCloudHsmOperationsApi : OpenStringEnum<XAmzTargetAmazonCloudHsmOperationsApi>
{
    private XAmzTargetAmazonCloudHsmOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudHsmOperationsApi BaldrApiServiceCopyBackupToRegion = new(
        "BaldrApiService.CopyBackupToRegion");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceCopyBackupToRegion, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceCopyBackupToRegion => onBaldrApiServiceCopyBackupToRegion(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceCopyBackupToRegion, Action<string> otherwise)
    {
        if (this == BaldrApiServiceCopyBackupToRegion) onBaldrApiServiceCopyBackupToRegion();
        else otherwise(Value);
    }
}
