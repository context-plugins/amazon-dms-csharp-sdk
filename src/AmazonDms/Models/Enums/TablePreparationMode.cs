using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// This setting determines how DMS handles the target tables before starting a data migration, either by leaving them untouched, dropping and recreating them, or truncating the existing data in the target tables.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TablePreparationMode>))]
public sealed class TablePreparationMode : OpenStringEnum<TablePreparationMode>
{
    private TablePreparationMode(string value) : base(value)
    {
    }

    public static readonly TablePreparationMode DoNothing = new("do-nothing");

    public static readonly TablePreparationMode Truncate = new("truncate");

    public static readonly TablePreparationMode DropTablesOnTarget = new("drop-tables-on-target");

    public TResult Match<TResult>(Func<TResult> onDoNothing,
        Func<TResult> onTruncate,
        Func<TResult> onDropTablesOnTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DoNothing => onDoNothing(),
            _ when this == Truncate => onTruncate(),
            _ when this == DropTablesOnTarget => onDropTablesOnTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onDoNothing, Action onTruncate, Action onDropTablesOnTarget, Action<string> otherwise)
    {
        if (this == DoNothing) onDoNothing();
        else if (this == Truncate) onTruncate();
        else if (this == DropTablesOnTarget) onDropTablesOnTarget();
        else otherwise(Value);
    }
}
