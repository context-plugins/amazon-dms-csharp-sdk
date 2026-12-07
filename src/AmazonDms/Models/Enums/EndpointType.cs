using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The type of endpoint. Valid values are source and target.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndpointType>))]
public sealed class EndpointType : OpenStringEnum<EndpointType>
{
    private EndpointType(string value) : base(value)
    {
    }

    public static readonly EndpointType Source = new("source");

    public static readonly EndpointType Target = new("target");

    public TResult Match<TResult>(Func<TResult> onSource, Func<TResult> onTarget, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Source => onSource(),
            _ when this == Target => onTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onSource, Action onTarget, Action<string> otherwise)
    {
        if (this == Source) onSource();
        else if (this == Target) onTarget();
        else otherwise(Value);
    }
}
