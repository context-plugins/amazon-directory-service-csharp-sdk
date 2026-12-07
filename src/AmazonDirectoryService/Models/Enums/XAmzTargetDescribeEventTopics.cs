using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventTopics>))]
public sealed class XAmzTargetDescribeEventTopics : OpenStringEnum<XAmzTargetDescribeEventTopics>
{
    private XAmzTargetDescribeEventTopics(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventTopics DirectoryService20150416DescribeEventTopics = new(
        "DirectoryService_20150416.DescribeEventTopics");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeEventTopics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeEventTopics => onDirectoryService20150416DescribeEventTopics(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeEventTopics, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeEventTopics) onDirectoryService20150416DescribeEventTopics();
        else otherwise(Value);
    }
}
