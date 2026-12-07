using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The mode of the cluster that was backed up.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Fips = new("FIPS");

    public static readonly Mode NonFips = new("NON_FIPS");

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
