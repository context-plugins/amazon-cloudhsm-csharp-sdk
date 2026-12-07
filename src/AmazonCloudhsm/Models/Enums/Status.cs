using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The status of the HSM.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Pending = new("PENDING");

    public static readonly Status Running = new("RUNNING");

    public static readonly Status Updating = new("UPDATING");

    public static readonly Status Suspended = new("SUSPENDED");

    public static readonly Status Terminating = new("TERMINATING");

    public static readonly Status Terminated = new("TERMINATED");

    public static readonly Status Degraded = new("DEGRADED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onRunning,
        Func<TResult> onUpdating,
        Func<TResult> onSuspended,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<TResult> onDegraded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Running => onRunning(),
            _ when this == Updating => onUpdating(),
            _ when this == Suspended => onSuspended(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ when this == Degraded => onDegraded(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onRunning,
        Action onUpdating,
        Action onSuspended,
        Action onTerminating,
        Action onTerminated,
        Action onDegraded,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Running) onRunning();
        else if (this == Updating) onUpdating();
        else if (this == Suspended) onSuspended();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else if (this == Degraded) onDegraded();
        else otherwise(Value);
    }
}
