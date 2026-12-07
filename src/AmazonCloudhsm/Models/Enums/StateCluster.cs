using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The cluster's state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateCluster>))]
public sealed class StateCluster : OpenStringEnum<StateCluster>
{
    private StateCluster(string value) : base(value)
    {
    }

    public static readonly StateCluster CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StateCluster Uninitialized = new("UNINITIALIZED");

    public static readonly StateCluster InitializeInProgress = new("INITIALIZE_IN_PROGRESS");

    public static readonly StateCluster Initialized = new("INITIALIZED");

    public static readonly StateCluster Active = new("ACTIVE");

    public static readonly StateCluster UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StateCluster ModifyInProgress = new("MODIFY_IN_PROGRESS");

    public static readonly StateCluster RollbackInProgress = new("ROLLBACK_IN_PROGRESS");

    public static readonly StateCluster DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StateCluster Deleted = new("DELETED");

    public static readonly StateCluster Degraded = new("DEGRADED");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onUninitialized,
        Func<TResult> onInitializeInProgress,
        Func<TResult> onInitialized,
        Func<TResult> onActive,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onModifyInProgress,
        Func<TResult> onRollbackInProgress,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleted,
        Func<TResult> onDegraded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == Uninitialized => onUninitialized(),
            _ when this == InitializeInProgress => onInitializeInProgress(),
            _ when this == Initialized => onInitialized(),
            _ when this == Active => onActive(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == ModifyInProgress => onModifyInProgress(),
            _ when this == RollbackInProgress => onRollbackInProgress(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == Deleted => onDeleted(),
            _ when this == Degraded => onDegraded(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onUninitialized,
        Action onInitializeInProgress,
        Action onInitialized,
        Action onActive,
        Action onUpdateInProgress,
        Action onModifyInProgress,
        Action onRollbackInProgress,
        Action onDeleteInProgress,
        Action onDeleted,
        Action onDegraded,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == Uninitialized) onUninitialized();
        else if (this == InitializeInProgress) onInitializeInProgress();
        else if (this == Initialized) onInitialized();
        else if (this == Active) onActive();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == ModifyInProgress) onModifyInProgress();
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == Deleted) onDeleted();
        else if (this == Degraded) onDegraded();
        else otherwise(Value);
    }
}
