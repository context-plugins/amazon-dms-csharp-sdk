using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The authentication type you use to access the MongoDB source endpoint. When when set to "no", user name and password parameters are not used and can be empty.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthType>))]
public sealed class AuthType : OpenStringEnum<AuthType>
{
    private AuthType(string value) : base(value)
    {
    }

    public static readonly AuthType No = new("no");

    public static readonly AuthType Password = new("password");

    public TResult Match<TResult>(Func<TResult> onNo, Func<TResult> onPassword, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == No => onNo(),
            _ when this == Password => onPassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onNo, Action onPassword, Action<string> otherwise)
    {
        if (this == No) onNo();
        else if (this == Password) onPassword();
        else otherwise(Value);
    }
}
