using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The state of the backup.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BackupState>))]
public sealed class BackupState : OpenStringEnum<BackupState>
{
    private BackupState(string value) : base(value)
    {
    }

    public static readonly BackupState CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly BackupState Ready = new("READY");

    public static readonly BackupState Deleted = new("DELETED");

    public static readonly BackupState PendingDeletion = new("PENDING_DELETION");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onReady,
        Func<TResult> onDeleted,
        Func<TResult> onPendingDeletion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == Ready => onReady(),
            _ when this == Deleted => onDeleted(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onReady,
        Action onDeleted,
        Action onPendingDeletion,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == Ready) onReady();
        else if (this == Deleted) onDeleted();
        else if (this == PendingDeletion) onPendingDeletion();
        else otherwise(Value);
    }
}
