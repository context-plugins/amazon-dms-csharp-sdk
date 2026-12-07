using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartExtensionPackAssociation>))]
public sealed class XAmzTargetStartExtensionPackAssociation : OpenStringEnum<XAmzTargetStartExtensionPackAssociation>
{
    private XAmzTargetStartExtensionPackAssociation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartExtensionPackAssociation AmazonDmSv20160101StartExtensionPackAssociation = new(
        "AmazonDMSv20160101.StartExtensionPackAssociation");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartExtensionPackAssociation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101StartExtensionPackAssociation => onAmazonDmSv20160101StartExtensionPackAssociation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartExtensionPackAssociation, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101StartExtensionPackAssociation) onAmazonDmSv20160101StartExtensionPackAssociation();
        else otherwise(Value);
    }
}
