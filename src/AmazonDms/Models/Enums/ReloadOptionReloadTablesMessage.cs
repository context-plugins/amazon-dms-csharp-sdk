using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Options for reload. Specify data-reload to reload the data and re-validate it if validation is enabled. Specify validate-only to re-validate the table. This option applies only when validation is enabled for the task. Valid values: data-reload, validate-only Default value is data-reload.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReloadOptionReloadTablesMessage>))]
public sealed class ReloadOptionReloadTablesMessage : OpenStringEnum<ReloadOptionReloadTablesMessage>
{
    private ReloadOptionReloadTablesMessage(string value) : base(value)
    {
    }

    public static readonly ReloadOptionReloadTablesMessage DataReload = new("data-reload");

    public static readonly ReloadOptionReloadTablesMessage ValidateOnly = new("validate-only");

    public TResult Match<TResult>(Func<TResult> onDataReload,
        Func<TResult> onValidateOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataReload => onDataReload(),
            _ when this == ValidateOnly => onValidateOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataReload, Action onValidateOnly, Action<string> otherwise)
    {
        if (this == DataReload) onDataReload();
        else if (this == ValidateOnly) onValidateOnly();
        else otherwise(Value);
    }
}
