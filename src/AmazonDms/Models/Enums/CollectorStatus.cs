using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The status of the Fleet Advisor collector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CollectorStatus>))]
public sealed class CollectorStatus : OpenStringEnum<CollectorStatus>
{
    private CollectorStatus(string value) : base(value)
    {
    }

    public static readonly CollectorStatus Unregistered = new("UNREGISTERED");

    public static readonly CollectorStatus Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onUnregistered,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unregistered => onUnregistered(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnregistered, Action onActive, Action<string> otherwise)
    {
        if (this == Unregistered) onUnregistered();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
