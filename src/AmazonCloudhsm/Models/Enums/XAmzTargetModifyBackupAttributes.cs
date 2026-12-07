using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyBackupAttributes>))]
public sealed class XAmzTargetModifyBackupAttributes : OpenStringEnum<XAmzTargetModifyBackupAttributes>
{
    private XAmzTargetModifyBackupAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyBackupAttributes BaldrApiServiceModifyBackupAttributes = new(
        "BaldrApiService.ModifyBackupAttributes");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceModifyBackupAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceModifyBackupAttributes => onBaldrApiServiceModifyBackupAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceModifyBackupAttributes, Action<string> otherwise)
    {
        if (this == BaldrApiServiceModifyBackupAttributes) onBaldrApiServiceModifyBackupAttributes();
        else otherwise(Value);
    }
}
