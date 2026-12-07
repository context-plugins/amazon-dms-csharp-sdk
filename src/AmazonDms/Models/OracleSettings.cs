using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record OracleSettings
{
    /// <summary>
    /// Set this attribute to set up table-level supplemental logging for the Oracle database. This attribute enables PRIMARY KEY supplemental logging on all tables selected for a migration task. If you use this option, you still need to enable database-level supplemental logging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddSupplementalLogging")]
    public bool? AddSupplementalLogging { get; init; }

    /// <summary>
    /// Specifies the ID of the destination for the archived redo logs. This value should be the same as a number in the dest_id column of the v$archived_log view. If you work with an additional redo log destination, use the AdditionalArchivedLogDestId option to specify the additional destination ID. Doing this improves performance by ensuring that the correct logs are accessed from the outset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArchivedLogDestId")]
    public int? ArchivedLogDestId { get; init; }

    /// <summary>
    /// Set this attribute with ArchivedLogDestId in a primary/ standby setup. This attribute is useful in the case of a switchover. In this case, DMS needs to know which destination to get archive redo logs from to read changes. This need arises because the previous primary instance is now a standby instance after switchover. Although DMS supports the use of the Oracle RESETLOGS option to open the database, never use RESETLOGS unless necessary. For additional information about RESETLOGS, see RMAN Data Repair Concepts in the Oracle Database Backup and Recovery User's Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalArchivedLogDestId")]
    public int? AdditionalArchivedLogDestId { get; init; }

    /// <summary>
    /// Specifies the IDs of one more destinations for one or more archived redo logs. These IDs are the values of the dest_id column in the v$archived_log view. Use this setting with the archivedLogDestId extra connection attribute in a primary-to-single setup or a primary-to-multiple-standby setup. This setting is useful in a switchover when you use an Oracle Data Guard database as a source. In this case, DMS needs information about what destination to get archive redo logs from to read changes. DMS needs this because after the switchover the previous primary is a standby instance. For example, in a
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraArchivedLogDestIds")]
    public IReadOnlyList<int>? ExtraArchivedLogDestIds { get; init; }

    /// <summary>
    /// Set this attribute to true to enable replication of Oracle tables containing columns that are nested tables or defined types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowSelectNestedTables")]
    public bool? AllowSelectNestedTables { get; init; }

    /// <summary>
    /// Set this attribute to change the number of threads that DMS configures to perform a change data capture (CDC) load using Oracle Automatic Storage Management (ASM). You can specify an integer value between 2 (the default) and 8 (the maximum). Use this attribute together with the readAheadBlocks attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParallelAsmReadThreads")]
    public int? ParallelAsmReadThreads { get; init; }

    /// <summary>
    /// Set this attribute to change the number of read-ahead blocks that DMS configures to perform a change data capture (CDC) load using Oracle Automatic Storage Management (ASM). You can specify an integer value between 1000 (the default) and 200,000 (the maximum).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadAheadBlocks")]
    public int? ReadAheadBlocks { get; init; }

    /// <summary>
    /// Set this attribute to false in order to use the Binary Reader to capture change data for an Amazon RDS for Oracle as the source. This tells the DMS instance to not access redo logs through any specified path prefix replacement using direct file access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessAlternateDirectly")]
    public bool? AccessAlternateDirectly { get; init; }

    /// <summary>
    /// Set this attribute to true in order to use the Binary Reader to capture change data for an Amazon RDS for Oracle as the source. This tells the DMS instance to use any specified prefix replacement to access all online redo logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseAlternateFolderForOnline")]
    public bool? UseAlternateFolderForOnline { get; init; }

    /// <summary>
    /// Set this string attribute to the required value in order to use the Binary Reader to capture change data for an Amazon RDS for Oracle as the source. This value specifies the default Oracle root used to access the redo logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OraclePathPrefix")]
    public string? OraclePathPrefix { get; init; }

    /// <summary>
    /// Set this string attribute to the required value in order to use the Binary Reader to capture change data for an Amazon RDS for Oracle as the source. This value specifies the path prefix used to replace the default Oracle root to access the redo logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsePathPrefix")]
    public string? UsePathPrefix { get; init; }

    /// <summary>
    /// Set this attribute to true in order to use the Binary Reader to capture change data for an Amazon RDS for Oracle as the source. This setting tells DMS instance to replace the default Oracle root with the specified usePathPrefix setting to access the redo logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplacePathPrefix")]
    public bool? ReplacePathPrefix { get; init; }

    /// <summary>
    /// Set this attribute to enable homogenous tablespace replication and create existing tables or indexes under the same tablespace on the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableHomogenousTablespace")]
    public bool? EnableHomogenousTablespace { get; init; }

    /// <summary>
    /// When set to true, this attribute helps to increase the commit rate on the Oracle target database by writing directly to tables and not writing a trail to database logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectPathNoLog")]
    public bool? DirectPathNoLog { get; init; }

    /// <summary>
    /// When this field is set to True, DMS only accesses the archived redo logs. If the archived redo logs are stored on Automatic Storage Management (ASM) only, the DMS user account needs to be granted ASM privileges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArchivedLogsOnly")]
    public bool? ArchivedLogsOnly { get; init; }

    /// <summary>
    /// For an Oracle source endpoint, your Oracle Automatic Storage Management (ASM) password. You can set this value from the asm_user_password value. You set this value as part of the comma-separated value that you set to the Password request parameter when you create the endpoint to access transaction logs using Binary Reader. For more information, see Configuration for change data capture (CDC) on an Oracle source database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AsmPassword")]
    public string? AsmPassword { get; init; }

    /// <summary>
    /// For an Oracle source endpoint, your ASM server address. You can set this value from the asm_server value. You set asm_server as part of the extra connection attribute string to access an Oracle server with Binary Reader that uses ASM. For more information, see Configuration for change data capture (CDC) on an Oracle source database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AsmServer")]
    public string? AsmServer { get; init; }

    /// <summary>
    /// For an Oracle source endpoint, your ASM user name. You can set this value from the asm_user value. You set asm_user as part of the extra connection attribute string to access an Oracle server with Binary Reader that uses ASM. For more information, see Configuration for change data capture (CDC) on an Oracle source database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AsmUser")]
    public string? AsmUser { get; init; }

    /// <summary>
    /// Specifies whether the length of a character column is in bytes or in characters. To indicate that the character column length is in characters, set this attribute to CHAR. Otherwise, the character column length is in bytes. Example: charLengthSemantics=CHAR;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CharLengthSemantics")]
    public CharLengthSemantics? CharLengthSemantics { get; init; }

    /// <summary>
    /// Database name for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    /// <summary>
    /// When set to true, this attribute specifies a parallel load when useDirectPathFullLoad is set to Y. This attribute also only applies when you use the DMS parallel load feature. Note that the target table cannot have any constraints or indexes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectPathParallelLoad")]
    public bool? DirectPathParallelLoad { get; init; }

    /// <summary>
    /// When set to true, this attribute causes a task to fail if the actual size of an LOB column is greater than the specified LobMaxSize. If a task is set to limited LOB mode and this option is set to true, the task fails instead of truncating the LOB data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailTasksOnLobTruncation")]
    public bool? FailTasksOnLobTruncation { get; init; }

    /// <summary>
    /// Specifies the number scale. You can select a scale up to 38, or you can select FLOAT. By default, the NUMBER data type is converted to precision 38, scale 10. Example: numberDataTypeScale=12
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberDatatypeScale")]
    public int? NumberDatatypeScale { get; init; }

    /// <summary>
    /// Endpoint connection password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Password")]
    public string? Password { get; init; }

    /// <summary>
    /// Endpoint TCP port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// When set to true, this attribute supports tablespace replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadTableSpaceName")]
    public bool? ReadTableSpaceName { get; init; }

    /// <summary>
    /// Specifies the number of seconds that the system waits before resending a query. Example: retryInterval=6;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryInterval")]
    public int? RetryInterval { get; init; }

    /// <summary>
    /// For an Oracle source endpoint, the transparent data encryption (TDE) password required by DMS to access Oracle redo logs encrypted by TDE using Binary Reader. It is also the TDE_Password part of the comma-separated value you set to the Password request parameter when you create the endpoint. The SecurityDbEncryption setting is related to this SecurityDbEncryptionName setting. For more information, see Supported encryption methods for using Oracle as a source for DMS in the Database Migration Service User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityDbEncryption")]
    public string? SecurityDbEncryption { get; init; }

    /// <summary>
    /// For an Oracle source endpoint, the name of a key used for the transparent data encryption (TDE) of the columns and tablespaces in an Oracle source database that is encrypted using TDE. The key value is the value of the SecurityDbEncryption setting. For more information on setting the key name value of SecurityDbEncryptionName, see the information and example for setting the securityDbEncryptionName extra connection attribute in Supported encryption methods for using Oracle as a source for DMS in the Database Migration Service User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityDbEncryptionName")]
    public string? SecurityDbEncryptionName { get; init; }

    /// <summary>
    /// Fully qualified domain name of the endpoint. For an Amazon RDS Oracle instance, this is the output of DescribeDBInstances, in the Endpoint.Address field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerName")]
    public string? ServerName { get; init; }

    /// <summary>
    /// Use this attribute to convert SDO_GEOMETRY to GEOJSON format. By default, DMS calls the SDO2GEOJSON custom function if present and accessible. Or you can create your own custom function that mimics the operation of SDOGEOJSON and set SpatialDataOptionToGeoJsonFunctionName to call it instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpatialDataOptionToGeoJsonFunctionName")]
    public string? SpatialDataOptionToGeoJsonFunctionName { get; init; }

    /// <summary>
    /// Use this attribute to specify a time in minutes for the delay in standby sync. If the source is an Oracle Active Data Guard standby database, use this attribute to specify the time lag between primary and standby databases. In DMS, you can create an Oracle CDC task that uses an Active Data Guard standby instance as a source for replicating ongoing changes. Doing this eliminates the need to connect to an active database that might be in production.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StandbyDelayTime")]
    public int? StandbyDelayTime { get; init; }

    /// <summary>
    /// Endpoint connection user name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// Set this attribute to True to capture change data using the Binary Reader utility. Set UseLogminerReader to False to set this attribute to True. To use Binary Reader with Amazon RDS for Oracle as the source, you set additional attributes. For more information about using this setting with Oracle Automatic Storage Management (ASM), see Using Oracle LogMiner or DMS Binary Reader for CDC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseBFile")]
    public bool? UseBFile { get; init; }

    /// <summary>
    /// Set this attribute to True to have DMS use a direct path full load. Specify this value to use the direct path protocol in the Oracle Call Interface (OCI). By using this OCI protocol, you can bulk-load Oracle target tables during a full load.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseDirectPathFullLoad")]
    public bool? UseDirectPathFullLoad { get; init; }

    /// <summary>
    /// Set this attribute to True to capture change data using the Oracle LogMiner utility (the default). Set this attribute to False if you want to access the redo logs as a binary file. When you set UseLogminerReader to False, also set UseBfile to True. For more information on this setting and using Oracle ASM, see Using Oracle LogMiner or DMS Binary Reader for CDC in the DMS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseLogminerReader")]
    public bool? UseLogminerReader { get; init; }

    /// <summary>
    /// The full Amazon Resource Name (ARN) of the IAM role that specifies DMS as the trusted entity and grants the required permissions to access the value in SecretsManagerSecret. The role must allow the iam:PassRole action. SecretsManagerSecret has the value of the Amazon Web Services Secrets Manager secret that allows access to the Oracle endpoint. You can specify one of two sets of values for these permissions. You can specify the values for this setting and SecretsManagerSecretId. Or you can specify clear-text values for UserName, Password, ServerName, and Port. You can't specify both. For more
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerAccessRoleArn")]
    public string? SecretsManagerAccessRoleArn { get; init; }

    /// <summary>
    /// The full ARN, partial ARN, or friendly name of the SecretsManagerSecret that contains the Oracle endpoint connection details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerSecretId")]
    public string? SecretsManagerSecretId { get; init; }

    /// <summary>
    /// Required only if your Oracle endpoint uses Automatic Storage Management (ASM). The full ARN of the IAM role that specifies DMS as the trusted entity and grants the required permissions to access the SecretsManagerOracleAsmSecret. This SecretsManagerOracleAsmSecret has the secret value that allows access to the Oracle ASM of the endpoint. You can specify one of two sets of values for these permissions. You can specify the values for this setting and SecretsManagerOracleAsmSecretId. Or you can specify clear-text values for AsmUser, AsmPassword, and AsmServerName. You can't specify both. For more
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerOracleAsmAccessRoleArn")]
    public string? SecretsManagerOracleAsmAccessRoleArn { get; init; }

    /// <summary>
    /// Required only if your Oracle endpoint uses Automatic Storage Management (ASM). The full ARN, partial ARN, or friendly name of the SecretsManagerOracleAsmSecret that contains the Oracle ASM connection details for the Oracle endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerOracleAsmSecretId")]
    public string? SecretsManagerOracleAsmSecretId { get; init; }

    /// <summary>
    /// Use the TrimSpaceInChar source endpoint setting to trim data on CHAR and NCHAR data types during migration. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrimSpaceInChar")]
    public bool? TrimSpaceInChar { get; init; }

    /// <summary>
    /// When true, converts timestamps with the timezone datatype to their UTC value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConvertTimestampWithZoneToUTC")]
    public bool? ConvertTimestampWithZoneToUtc { get; init; }

    /// <summary>
    /// The timeframe in minutes to check for open transactions for a CDC-only task. You can specify an integer value between 0 (the default) and 240 (the maximum). This parameter is only valid in DMS version 3.5.0 and later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenTransactionWindow")]
    public int? OpenTransactionWindow { get; init; }

    /// <summary>
    /// Specifies the authentication method to be used with Oracle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationMethod")]
    public AuthenticationMethodOracleSettings? AuthenticationMethod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OracleSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddSupplementalLogging.ValueEquals(other.AddSupplementalLogging)
            && ArchivedLogDestId.ValueEquals(other.ArchivedLogDestId)
            && AdditionalArchivedLogDestId.ValueEquals(other.AdditionalArchivedLogDestId)
            && ExtraArchivedLogDestIds.ValueEquals(other.ExtraArchivedLogDestIds)
            && AllowSelectNestedTables.ValueEquals(other.AllowSelectNestedTables)
            && ParallelAsmReadThreads.ValueEquals(other.ParallelAsmReadThreads)
            && ReadAheadBlocks.ValueEquals(other.ReadAheadBlocks)
            && AccessAlternateDirectly.ValueEquals(other.AccessAlternateDirectly)
            && UseAlternateFolderForOnline.ValueEquals(other.UseAlternateFolderForOnline)
            && OraclePathPrefix.ValueEquals(other.OraclePathPrefix)
            && UsePathPrefix.ValueEquals(other.UsePathPrefix)
            && ReplacePathPrefix.ValueEquals(other.ReplacePathPrefix)
            && EnableHomogenousTablespace.ValueEquals(other.EnableHomogenousTablespace)
            && DirectPathNoLog.ValueEquals(other.DirectPathNoLog)
            && ArchivedLogsOnly.ValueEquals(other.ArchivedLogsOnly)
            && AsmPassword.ValueEquals(other.AsmPassword)
            && AsmServer.ValueEquals(other.AsmServer)
            && AsmUser.ValueEquals(other.AsmUser)
            && CharLengthSemantics.ValueEquals(other.CharLengthSemantics)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && DirectPathParallelLoad.ValueEquals(other.DirectPathParallelLoad)
            && FailTasksOnLobTruncation.ValueEquals(other.FailTasksOnLobTruncation)
            && NumberDatatypeScale.ValueEquals(other.NumberDatatypeScale)
            && Password.ValueEquals(other.Password)
            && Port.ValueEquals(other.Port)
            && ReadTableSpaceName.ValueEquals(other.ReadTableSpaceName)
            && RetryInterval.ValueEquals(other.RetryInterval)
            && SecurityDbEncryption.ValueEquals(other.SecurityDbEncryption)
            && SecurityDbEncryptionName.ValueEquals(other.SecurityDbEncryptionName)
            && ServerName.ValueEquals(other.ServerName)
            && SpatialDataOptionToGeoJsonFunctionName.ValueEquals(other.SpatialDataOptionToGeoJsonFunctionName)
            && StandbyDelayTime.ValueEquals(other.StandbyDelayTime)
            && Username.ValueEquals(other.Username)
            && UseBFile.ValueEquals(other.UseBFile)
            && UseDirectPathFullLoad.ValueEquals(other.UseDirectPathFullLoad)
            && UseLogminerReader.ValueEquals(other.UseLogminerReader)
            && SecretsManagerAccessRoleArn.ValueEquals(other.SecretsManagerAccessRoleArn)
            && SecretsManagerSecretId.ValueEquals(other.SecretsManagerSecretId)
            && SecretsManagerOracleAsmAccessRoleArn.ValueEquals(other.SecretsManagerOracleAsmAccessRoleArn)
            && SecretsManagerOracleAsmSecretId.ValueEquals(other.SecretsManagerOracleAsmSecretId)
            && TrimSpaceInChar.ValueEquals(other.TrimSpaceInChar)
            && ConvertTimestampWithZoneToUtc.ValueEquals(other.ConvertTimestampWithZoneToUtc)
            && OpenTransactionWindow.ValueEquals(other.OpenTransactionWindow)
            && AuthenticationMethod.ValueEquals(other.AuthenticationMethod)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddSupplementalLogging);
        hash.AddValue(ArchivedLogDestId);
        hash.AddValue(AdditionalArchivedLogDestId);
        hash.AddValue(ExtraArchivedLogDestIds);
        hash.AddValue(AllowSelectNestedTables);
        hash.AddValue(ParallelAsmReadThreads);
        hash.AddValue(ReadAheadBlocks);
        hash.AddValue(AccessAlternateDirectly);
        hash.AddValue(UseAlternateFolderForOnline);
        hash.AddValue(OraclePathPrefix);
        hash.AddValue(UsePathPrefix);
        hash.AddValue(ReplacePathPrefix);
        hash.AddValue(EnableHomogenousTablespace);
        hash.AddValue(DirectPathNoLog);
        hash.AddValue(ArchivedLogsOnly);
        hash.AddValue(AsmPassword);
        hash.AddValue(AsmServer);
        hash.AddValue(AsmUser);
        hash.AddValue(CharLengthSemantics);
        hash.AddValue(DatabaseName);
        hash.AddValue(DirectPathParallelLoad);
        hash.AddValue(FailTasksOnLobTruncation);
        hash.AddValue(NumberDatatypeScale);
        hash.AddValue(Password);
        hash.AddValue(Port);
        hash.AddValue(ReadTableSpaceName);
        hash.AddValue(RetryInterval);
        hash.AddValue(SecurityDbEncryption);
        hash.AddValue(SecurityDbEncryptionName);
        hash.AddValue(ServerName);
        hash.AddValue(SpatialDataOptionToGeoJsonFunctionName);
        hash.AddValue(StandbyDelayTime);
        hash.AddValue(Username);
        hash.AddValue(UseBFile);
        hash.AddValue(UseDirectPathFullLoad);
        hash.AddValue(UseLogminerReader);
        hash.AddValue(SecretsManagerAccessRoleArn);
        hash.AddValue(SecretsManagerSecretId);
        hash.AddValue(SecretsManagerOracleAsmAccessRoleArn);
        hash.AddValue(SecretsManagerOracleAsmSecretId);
        hash.AddValue(TrimSpaceInChar);
        hash.AddValue(ConvertTimestampWithZoneToUtc);
        hash.AddValue(OpenTransactionWindow);
        hash.AddValue(AuthenticationMethod);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
