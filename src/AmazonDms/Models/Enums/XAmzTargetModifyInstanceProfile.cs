using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyInstanceProfile>))]
public sealed class XAmzTargetModifyInstanceProfile : OpenStringEnum<XAmzTargetModifyInstanceProfile>
{
    private XAmzTargetModifyInstanceProfile(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyInstanceProfile AmazonDmSv20160101ModifyInstanceProfile = new(
        "AmazonDMSv20160101.ModifyInstanceProfile");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyInstanceProfile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ModifyInstanceProfile => onAmazonDmSv20160101ModifyInstanceProfile(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyInstanceProfile, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyInstanceProfile) onAmazonDmSv20160101ModifyInstanceProfile();
        else otherwise(Value);
    }
}
