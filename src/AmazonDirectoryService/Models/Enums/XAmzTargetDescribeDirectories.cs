using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDirectories>))]
public sealed class XAmzTargetDescribeDirectories : OpenStringEnum<XAmzTargetDescribeDirectories>
{
    private XAmzTargetDescribeDirectories(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDirectories DirectoryService20150416DescribeDirectories = new(
        "DirectoryService_20150416.DescribeDirectories");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeDirectories,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeDirectories => onDirectoryService20150416DescribeDirectories(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeDirectories, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeDirectories) onDirectoryService20150416DescribeDirectories();
        else otherwise(Value);
    }
}
