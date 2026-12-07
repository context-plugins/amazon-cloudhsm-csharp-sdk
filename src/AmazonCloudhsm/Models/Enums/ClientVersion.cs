using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

/// <summary>
/// The client version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClientVersion>))]
public sealed class ClientVersion : OpenStringEnum<ClientVersion>
{
    private ClientVersion(string value) : base(value)
    {
    }

    public static readonly ClientVersion _51 = new("5.1");

    public static readonly ClientVersion _53 = new("5.3");

    public TResult Match<TResult>(Func<TResult> on_51, Func<TResult> on_53, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _51 => on_51(),
            _ when this == _53 => on_53(),
            _ => otherwise(Value)
        };

    public void Match(Action on_51, Action on_53, Action<string> otherwise)
    {
        if (this == _51) on_51();
        else if (this == _53) on_53();
        else otherwise(Value);
    }
}
