using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The authentication mechanism you use to access the MongoDB source endpoint. For the default value, in MongoDB version 2.x, "default" is "mongodb_cr". For MongoDB version 3.x or later, "default" is "scram_sha_1". This setting isn't used when AuthType is set to "no".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthMechanism>))]
public sealed class AuthMechanism : OpenStringEnum<AuthMechanism>
{
    private AuthMechanism(string value) : base(value)
    {
    }

    public static readonly AuthMechanism Default = new("default");

    public static readonly AuthMechanism MongodbCr = new("mongodb_cr");

    public static readonly AuthMechanism ScramSha1 = new("scram_sha_1");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onMongodbCr,
        Func<TResult> onScramSha1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == MongodbCr => onMongodbCr(),
            _ when this == ScramSha1 => onScramSha1(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onMongodbCr, Action onScramSha1, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == MongodbCr) onMongodbCr();
        else if (this == ScramSha1) onScramSha1();
        else otherwise(Value);
    }
}
