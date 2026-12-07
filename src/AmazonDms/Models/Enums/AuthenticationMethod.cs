using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// This attribute allows you to specify the authentication method as "iam auth".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationMethod>))]
public sealed class AuthenticationMethod : OpenStringEnum<AuthenticationMethod>
{
    private AuthenticationMethod(string value) : base(value)
    {
    }

    public static readonly AuthenticationMethod Password = new("password");

    public static readonly AuthenticationMethod Iam = new("iam");

    public TResult Match<TResult>(Func<TResult> onPassword, Func<TResult> onIam, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Password => onPassword(),
            _ when this == Iam => onIam(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassword, Action onIam, Action<string> otherwise)
    {
        if (this == Password) onPassword();
        else if (this == Iam) onIam();
        else otherwise(Value);
    }
}
