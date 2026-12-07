using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The mode to use in the cluster. The allowed values are FIPS and NON_FIPS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeCreateClusterRequest>))]
public sealed class ModeCreateClusterRequest : OpenStringEnum<ModeCreateClusterRequest>
{
    private ModeCreateClusterRequest(string value) : base(value)
    {
    }

    public static readonly ModeCreateClusterRequest Fips = new("FIPS");

    public static readonly ModeCreateClusterRequest NonFips = new("NON_FIPS");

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
