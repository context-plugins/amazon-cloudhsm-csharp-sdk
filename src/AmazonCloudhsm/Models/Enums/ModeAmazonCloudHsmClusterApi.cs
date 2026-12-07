using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The mode of the cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeAmazonCloudHsmClusterApi>))]
public sealed class ModeAmazonCloudHsmClusterApi : OpenStringEnum<ModeAmazonCloudHsmClusterApi>
{
    private ModeAmazonCloudHsmClusterApi(string value) : base(value)
    {
    }

    public static readonly ModeAmazonCloudHsmClusterApi Fips = new("FIPS");

    public static readonly ModeAmazonCloudHsmClusterApi NonFips = new("NON_FIPS");

    public TResult Match<TResult>(Func<TResult> onFips, Func<TResult> onNonFips, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fips => onFips(),
            _ when this == NonFips => onNonFips(),
            _ => otherwise(Value)
        };

    public void Match(Action onFips, Action onNonFips, Action<string> otherwise)
    {
        if (this == Fips) onFips();
        else if (this == NonFips) onNonFips();
        else otherwise(Value);
    }
}
