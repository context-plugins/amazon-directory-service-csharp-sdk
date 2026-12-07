using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRegions>))]
public sealed class XAmzTargetDescribeRegions : OpenStringEnum<XAmzTargetDescribeRegions>
{
    private XAmzTargetDescribeRegions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRegions DirectoryService20150416DescribeRegions = new(
        "DirectoryService_20150416.DescribeRegions");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeRegions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DescribeRegions => onDirectoryService20150416DescribeRegions(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeRegions, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeRegions) onDirectoryService20150416DescribeRegions();
        else otherwise(Value);
    }
}
