using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRestoreBackup>))]
public sealed class XAmzTargetRestoreBackup : OpenStringEnum<XAmzTargetRestoreBackup>
{
    private XAmzTargetRestoreBackup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRestoreBackup BaldrApiServiceRestoreBackup = new("BaldrApiService.RestoreBackup");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceRestoreBackup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceRestoreBackup => onBaldrApiServiceRestoreBackup(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceRestoreBackup, Action<string> otherwise)
    {
        if (this == BaldrApiServiceRestoreBackup) onBaldrApiServiceRestoreBackup();
        else otherwise(Value);
    }
}
