using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The status of the schema.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Successful = new("successful");

    public static readonly Status Failed = new("failed");

    public static readonly Status Refreshing = new("refreshing");

    public TResult Match<TResult>(Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<TResult> onRefreshing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ when this == Refreshing => onRefreshing(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccessful, Action onFailed, Action onRefreshing, Action<string> otherwise)
    {
        if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else if (this == Refreshing) onRefreshing();
        else otherwise(Value);
    }
}
