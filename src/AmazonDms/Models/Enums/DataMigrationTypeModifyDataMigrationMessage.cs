using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The new migration type for the data migration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataMigrationTypeModifyDataMigrationMessage>))]
public sealed class DataMigrationTypeModifyDataMigrationMessage : OpenStringEnum<DataMigrationTypeModifyDataMigrationMessage>
{
    private DataMigrationTypeModifyDataMigrationMessage(string value) : base(value)
    {
    }

    public static readonly DataMigrationTypeModifyDataMigrationMessage FullLoad = new("full-load");

    public static readonly DataMigrationTypeModifyDataMigrationMessage Cdc = new("cdc");

    public static readonly DataMigrationTypeModifyDataMigrationMessage FullLoadAndCdc = new("full-load-and-cdc");

    public TResult Match<TResult>(Func<TResult> onFullLoad,
        Func<TResult> onCdc,
        Func<TResult> onFullLoadAndCdc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FullLoad => onFullLoad(),
            _ when this == Cdc => onCdc(),
            _ when this == FullLoadAndCdc => onFullLoadAndCdc(),
            _ => otherwise(Value)
        };

    public void Match(Action onFullLoad, Action onCdc, Action onFullLoadAndCdc, Action<string> otherwise)
    {
        if (this == FullLoad) onFullLoad();
        else if (this == Cdc) onCdc();
        else if (this == FullLoadAndCdc) onFullLoadAndCdc();
        else otherwise(Value);
    }
}
