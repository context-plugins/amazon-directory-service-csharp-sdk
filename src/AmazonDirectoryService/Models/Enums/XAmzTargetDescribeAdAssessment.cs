using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAdAssessment>))]
public sealed class XAmzTargetDescribeAdAssessment : OpenStringEnum<XAmzTargetDescribeAdAssessment>
{
    private XAmzTargetDescribeAdAssessment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAdAssessment DirectoryService20150416DescribeAdAssessment = new(
        "DirectoryService_20150416.DescribeADAssessment");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeAdAssessment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeAdAssessment => onDirectoryService20150416DescribeAdAssessment(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeAdAssessment, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeAdAssessment) onDirectoryService20150416DescribeAdAssessment();
        else otherwise(Value);
    }
}
