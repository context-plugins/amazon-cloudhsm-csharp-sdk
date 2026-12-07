using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The cluster's backup policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BackupPolicy>))]
public sealed class BackupPolicy : OpenStringEnum<BackupPolicy>
{
    private BackupPolicy(string value) : base(value)
    {
    }

    public static readonly BackupPolicy Default = new("DEFAULT");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else otherwise(Value);
    }
}
