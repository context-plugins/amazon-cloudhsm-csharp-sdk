using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource CloudHsmFrontendServiceListTagsForResource = new(
        "CloudHsmFrontendService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudHsmFrontendServiceListTagsForResource => onCloudHsmFrontendServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceListTagsForResource, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceListTagsForResource) onCloudHsmFrontendServiceListTagsForResource();
        else otherwise(Value);
    }
}
