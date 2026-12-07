using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The value returned when the specified EngineVersion of the replication instance is in Beta or test mode. This indicates some features might not work as expected. DMS supports the ReleaseStatus parameter in versions 3.1.4 and later.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReleaseStatus>))]
public sealed class ReleaseStatus : OpenStringEnum<ReleaseStatus>
{
    private ReleaseStatus(string value) : base(value)
    {
    }

    public static readonly ReleaseStatus Beta = new("beta");

    public static readonly ReleaseStatus Prod = new("prod");

    public TResult Match<TResult>(Func<TResult> onBeta, Func<TResult> onProd, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Beta => onBeta(),
            _ when this == Prod => onProd(),
            _ => otherwise(Value)
        };

    public void Match(Action onBeta, Action onProd, Action<string> otherwise)
    {
        if (this == Beta) onBeta();
        else if (this == Prod) onProd();
        else otherwise(Value);
    }
}
