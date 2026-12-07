using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Name of the migration type that each provided individual assessment must support.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MigrationTypeDescribeApplicableIndividualAssessmentsMessage>))]
public sealed class MigrationTypeDescribeApplicableIndividualAssessmentsMessage : OpenStringEnum<MigrationTypeDescribeApplicableIndividualAssessmentsMessage>
{
    private MigrationTypeDescribeApplicableIndividualAssessmentsMessage(string value) : base(value)
    {
    }

    public static readonly MigrationTypeDescribeApplicableIndividualAssessmentsMessage FullLoad = new("full-load");

    public static readonly MigrationTypeDescribeApplicableIndividualAssessmentsMessage Cdc = new("cdc");

    public static readonly MigrationTypeDescribeApplicableIndividualAssessmentsMessage FullLoadAndCdc = new(
        "full-load-and-cdc");

    public TResult Match<TResult>(Func<TResult> onFullLoad,
        Func<TResult> onCdc,
        Func<TResult> onFullLoadAndCdc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FullLoad => onFullLoad(),
            _ when this == Cdc => onCdc(),
            _ when this == FullLoadAndCdc => onFullLoadAndCdc(),
            _ => otherwise(Value)
        };

    public void Match(Action onFullLoad, Action onCdc, Action onFullLoadAndCdc, Action<string> otherwise)
    {
        if (this == FullLoad) onFullLoad();
        else if (this == Cdc) onCdc();
        else if (this == FullLoadAndCdc) onFullLoadAndCdc();
        else otherwise(Value);
    }
}
