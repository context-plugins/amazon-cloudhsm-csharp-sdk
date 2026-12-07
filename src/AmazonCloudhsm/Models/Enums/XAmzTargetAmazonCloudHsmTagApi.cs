using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudHsmTagApi>))]
public sealed class XAmzTargetAmazonCloudHsmTagApi : OpenStringEnum<XAmzTargetAmazonCloudHsmTagApi>
{
    private XAmzTargetAmazonCloudHsmTagApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudHsmTagApi CloudHsmFrontendServiceAddTagsToResource = new(
        "CloudHsmFrontendService.AddTagsToResource");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceAddTagsToResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceAddTagsToResource => onCloudHsmFrontendServiceAddTagsToResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceAddTagsToResource, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceAddTagsToResource) onCloudHsmFrontendServiceAddTagsToResource();
        else otherwise(Value);
    }
}
