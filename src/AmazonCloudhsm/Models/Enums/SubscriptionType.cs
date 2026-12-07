using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Enum;

namespace AmazonCloudhsm.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SubscriptionType>))]
public sealed class SubscriptionType : OpenStringEnum<SubscriptionType>
{
    private SubscriptionType(string value) : base(value)
    {
    }

    public static readonly SubscriptionType Production = new("PRODUCTION");

    public TResult Match<TResult>(Func<TResult> onProduction, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Production => onProduction(),
            _ => otherwise(Value)
        };

    public void Match(Action onProduction, Action<string> otherwise)
    {
        if (this == Production) onProduction();
        else otherwise(Value);
    }
}
