using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The type of authentication to perform when connecting to a Redis target. Options include none, auth-token, and auth-role. The auth-token option requires an AuthPassword value to be provided. The auth-role option requires AuthUserName and AuthPassword values to be provided.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthTypeRedisSettings>))]
public sealed class AuthTypeRedisSettings : OpenStringEnum<AuthTypeRedisSettings>
{
    private AuthTypeRedisSettings(string value) : base(value)
    {
    }

    public static readonly AuthTypeRedisSettings None = new("none");

    public static readonly AuthTypeRedisSettings AuthRole = new("auth-role");

    public static readonly AuthTypeRedisSettings AuthToken = new("auth-token");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onAuthRole,
        Func<TResult> onAuthToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == AuthRole => onAuthRole(),
            _ when this == AuthToken => onAuthToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onAuthRole, Action onAuthToken, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == AuthRole) onAuthRole();
        else if (this == AuthToken) onAuthToken();
        else otherwise(Value);
    }
}
