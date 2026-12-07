using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The type of backup retention policy. For the DAYS type, the value is the number of days to retain backups.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Days = new("DAYS");

    public TResult Match<TResult>(Func<TResult> onDays, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Days => onDays(),
            _ => otherwise(Value)
        };

    public void Match(Action onDays, Action<string> otherwise)
    {
        if (this == Days) onDays();
        else otherwise(Value);
    }
}
