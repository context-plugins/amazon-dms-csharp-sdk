using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetTargetSelectionRules>))]
public sealed class XAmzTargetGetTargetSelectionRules : OpenStringEnum<XAmzTargetGetTargetSelectionRules>
{
    private XAmzTargetGetTargetSelectionRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetTargetSelectionRules AmazonDmSv20160101GetTargetSelectionRules = new(
        "AmazonDMSv20160101.GetTargetSelectionRules");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101GetTargetSelectionRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101GetTargetSelectionRules => onAmazonDmSv20160101GetTargetSelectionRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101GetTargetSelectionRules, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101GetTargetSelectionRules) onAmazonDmSv20160101GetTargetSelectionRules();
        else otherwise(Value);
    }
}
