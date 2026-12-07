using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Indicates the mode used to fetch CDC data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TlogAccessMode>))]
public sealed class TlogAccessMode : OpenStringEnum<TlogAccessMode>
{
    private TlogAccessMode(string value) : base(value)
    {
    }

    public static readonly TlogAccessMode BackupOnly = new("BackupOnly");

    public static readonly TlogAccessMode PreferBackup = new("PreferBackup");

    public static readonly TlogAccessMode PreferTlog = new("PreferTlog");

    public static readonly TlogAccessMode TlogOnly = new("TlogOnly");

    public TResult Match<TResult>(Func<TResult> onBackupOnly,
        Func<TResult> onPreferBackup,
        Func<TResult> onPreferTlog,
        Func<TResult> onTlogOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BackupOnly => onBackupOnly(),
            _ when this == PreferBackup => onPreferBackup(),
            _ when this == PreferTlog => onPreferTlog(),
            _ when this == TlogOnly => onTlogOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onBackupOnly,
        Action onPreferBackup,
        Action onPreferTlog,
        Action onTlogOnly,
        Action<string> otherwise)
    {
        if (this == BackupOnly) onBackupOnly();
        else if (this == PreferBackup) onPreferBackup();
        else if (this == PreferTlog) onPreferTlog();
        else if (this == TlogOnly) onTlogOnly();
        else otherwise(Value);
    }
}
