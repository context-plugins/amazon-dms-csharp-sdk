using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AssessmentReportType>))]
public sealed class AssessmentReportType : OpenStringEnum<AssessmentReportType>
{
    private AssessmentReportType(string value) : base(value)
    {
    }

    public static readonly AssessmentReportType Pdf = new("pdf");

    public static readonly AssessmentReportType Csv = new("csv");

    public TResult Match<TResult>(Func<TResult> onPdf, Func<TResult> onCsv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pdf => onPdf(),
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onPdf, Action onCsv, Action<string> otherwise)
    {
        if (this == Pdf) onPdf();
        else if (this == Csv) onCsv();
        else otherwise(Value);
    }
}
