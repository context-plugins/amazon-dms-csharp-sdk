using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteInstanceProfile>))]
public sealed class XAmzTargetDeleteInstanceProfile : OpenStringEnum<XAmzTargetDeleteInstanceProfile>
{
    private XAmzTargetDeleteInstanceProfile(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteInstanceProfile AmazonDmSv20160101DeleteInstanceProfile = new(
        "AmazonDMSv20160101.DeleteInstanceProfile");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteInstanceProfile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteInstanceProfile => onAmazonDmSv20160101DeleteInstanceProfile(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteInstanceProfile, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteInstanceProfile) onAmazonDmSv20160101DeleteInstanceProfile();
        else otherwise(Value);
    }
}
