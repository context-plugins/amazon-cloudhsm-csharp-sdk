using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The state of the high-availability partition group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonCloudHsmHapgApi>))]
public sealed class StateAmazonCloudHsmHapgApi : OpenStringEnum<StateAmazonCloudHsmHapgApi>
{
    private StateAmazonCloudHsmHapgApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonCloudHsmHapgApi Ready = new("READY");

    public static readonly StateAmazonCloudHsmHapgApi Updating = new("UPDATING");

    public static readonly StateAmazonCloudHsmHapgApi Degraded = new("DEGRADED");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onUpdating,
        Func<TResult> onDegraded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Updating => onUpdating(),
            _ when this == Degraded => onDegraded(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onUpdating, Action onDegraded, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Updating) onUpdating();
        else if (this == Degraded) onDegraded();
        else otherwise(Value);
    }
}
