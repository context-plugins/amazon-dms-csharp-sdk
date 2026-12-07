using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Whether the collector version is up to date.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VersionStatus>))]
public sealed class VersionStatus : OpenStringEnum<VersionStatus>
{
    private VersionStatus(string value) : base(value)
    {
    }

    public static readonly VersionStatus UpToDate = new("UP_TO_DATE");

    public static readonly VersionStatus Outdated = new("OUTDATED");

    public static readonly VersionStatus Unsupported = new("UNSUPPORTED");

    public TResult Match<TResult>(Func<TResult> onUpToDate,
        Func<TResult> onOutdated,
        Func<TResult> onUnsupported,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UpToDate => onUpToDate(),
            _ when this == Outdated => onOutdated(),
            _ when this == Unsupported => onUnsupported(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpToDate, Action onOutdated, Action onUnsupported, Action<string> otherwise)
    {
        if (this == UpToDate) onUpToDate();
        else if (this == Outdated) onOutdated();
        else if (this == Unsupported) onUnsupported();
        else otherwise(Value);
    }
}
