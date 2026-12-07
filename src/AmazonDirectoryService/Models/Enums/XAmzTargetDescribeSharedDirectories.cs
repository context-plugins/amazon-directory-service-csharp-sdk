using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSharedDirectories>))]
public sealed class XAmzTargetDescribeSharedDirectories : OpenStringEnum<XAmzTargetDescribeSharedDirectories>
{
    private XAmzTargetDescribeSharedDirectories(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSharedDirectories DirectoryService20150416DescribeSharedDirectories = new(
        "DirectoryService_20150416.DescribeSharedDirectories");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeSharedDirectories,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeSharedDirectories => onDirectoryService20150416DescribeSharedDirectories(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeSharedDirectories, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DescribeSharedDirectories) onDirectoryService20150416DescribeSharedDirectories();
        else otherwise(Value);
    }
}
