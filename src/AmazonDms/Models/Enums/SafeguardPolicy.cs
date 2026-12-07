using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Use this attribute to minimize the need to access the backup log and enable DMS to prevent truncation using one of the following two methods. Start transactions in the database: This is the default method. When this method is used, DMS prevents TLOG truncation by mimicking a transaction in the database. As long as such a transaction is open, changes that appear after the transaction started aren't truncated. If you need Microsoft Replication to be enabled in your database, then you must choose this method. Exclusively use sp_repldone within a single task: When this method is used, DMS reads th
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SafeguardPolicy>))]
public sealed class SafeguardPolicy : OpenStringEnum<SafeguardPolicy>
{
    private SafeguardPolicy(string value) : base(value)
    {
    }

    public static readonly SafeguardPolicy RelyOnSqlServerReplicationAgent = new(
        "rely-on-sql-server-replication-agent");

    public static readonly SafeguardPolicy ExclusiveAutomaticTruncation = new("exclusive-automatic-truncation");

    public static readonly SafeguardPolicy SharedAutomaticTruncation = new("shared-automatic-truncation");

    public TResult Match<TResult>(Func<TResult> onRelyOnSqlServerReplicationAgent,
        Func<TResult> onExclusiveAutomaticTruncation,
        Func<TResult> onSharedAutomaticTruncation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RelyOnSqlServerReplicationAgent => onRelyOnSqlServerReplicationAgent(),
            _ when this == ExclusiveAutomaticTruncation => onExclusiveAutomaticTruncation(),
            _ when this == SharedAutomaticTruncation => onSharedAutomaticTruncation(),
            _ => otherwise(Value)
        };

    public void Match(Action onRelyOnSqlServerReplicationAgent,
        Action onExclusiveAutomaticTruncation,
        Action onSharedAutomaticTruncation,
        Action<string> otherwise)
    {
        if (this == RelyOnSqlServerReplicationAgent) onRelyOnSqlServerReplicationAgent();
        else if (this == ExclusiveAutomaticTruncation) onExclusiveAutomaticTruncation();
        else if (this == SharedAutomaticTruncation) onSharedAutomaticTruncation();
        else otherwise(Value);
    }
}
