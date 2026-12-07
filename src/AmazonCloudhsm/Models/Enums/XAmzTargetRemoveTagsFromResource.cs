using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveTagsFromResource>))]
public sealed class XAmzTargetRemoveTagsFromResource : OpenStringEnum<XAmzTargetRemoveTagsFromResource>
{
    private XAmzTargetRemoveTagsFromResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveTagsFromResource CloudHsmFrontendServiceRemoveTagsFromResource = new(
        "CloudHsmFrontendService.RemoveTagsFromResource");

    public TResult Match<TResult>(Func<TResult> onCloudHsmFrontendServiceRemoveTagsFromResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CloudHsmFrontendServiceRemoveTagsFromResource => onCloudHsmFrontendServiceRemoveTagsFromResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudHsmFrontendServiceRemoveTagsFromResource, Action<string> otherwise)
    {
        if (this == CloudHsmFrontendServiceRemoveTagsFromResource) onCloudHsmFrontendServiceRemoveTagsFromResource();
        else otherwise(Value);
    }
}
