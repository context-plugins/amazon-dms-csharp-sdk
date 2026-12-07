using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies the authentication method to be used with Microsoft SQL Server.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationMethodMicrosoftSqlServerSettings>))]
public sealed class AuthenticationMethodMicrosoftSqlServerSettings : OpenStringEnum<AuthenticationMethodMicrosoftSqlServerSettings>
{
    private AuthenticationMethodMicrosoftSqlServerSettings(string value) : base(value)
    {
    }

    public static readonly AuthenticationMethodMicrosoftSqlServerSettings Password = new("password");

    public static readonly AuthenticationMethodMicrosoftSqlServerSettings Kerberos = new("kerberos");

    public TResult Match<TResult>(Func<TResult> onPassword,
        Func<TResult> onKerberos,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Password => onPassword(),
            _ when this == Kerberos => onKerberos(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassword, Action onKerberos, Action<string> otherwise)
    {
        if (this == Password) onPassword();
        else if (this == Kerberos) onKerberos();
        else otherwise(Value);
    }
}
