using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The HSM's state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly State Active = new("ACTIVE");

    public static readonly State Degraded = new("DEGRADED");

    public static readonly State DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly State Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onActive,
        Func<TResult> onDegraded,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == Active => onActive(),
            _ when this == Degraded => onDegraded(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onActive,
        Action onDegraded,
        Action onDeleteInProgress,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == Active) onActive();
        else if (this == Degraded) onDegraded();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
