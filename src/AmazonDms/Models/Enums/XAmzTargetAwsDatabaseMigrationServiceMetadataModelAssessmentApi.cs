using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi>))]
public sealed class XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi : OpenStringEnum<XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi>
{
    private XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi AmazonDmSv20160101DescribeMetadataModelAssessments = new(
        "AmazonDMSv20160101.DescribeMetadataModelAssessments");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeMetadataModelAssessments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeMetadataModelAssessments => onAmazonDmSv20160101DescribeMetadataModelAssessments(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeMetadataModelAssessments, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeMetadataModelAssessments) onAmazonDmSv20160101DescribeMetadataModelAssessments();
        else otherwise(Value);
    }
}
