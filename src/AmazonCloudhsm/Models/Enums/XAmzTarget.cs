using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget BaldrApiServiceDeleteBackup = new("BaldrApiService.DeleteBackup");

    public TResult Match<TResult>(Func<TResult> onBaldrApiServiceDeleteBackup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BaldrApiServiceDeleteBackup => onBaldrApiServiceDeleteBackup(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaldrApiServiceDeleteBackup, Action<string> otherwise)
    {
        if (this == BaldrApiServiceDeleteBackup) onBaldrApiServiceDeleteBackup();
        else otherwise(Value);
    }
}
