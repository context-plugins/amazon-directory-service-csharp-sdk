using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSnapshots>))]
public sealed class XAmzTargetDescribeSnapshots : OpenStringEnum<XAmzTargetDescribeSnapshots>
{
    private XAmzTargetDescribeSnapshots(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSnapshots DirectoryService20150416DescribeSnapshots = new(
        "DirectoryService_20150416.DescribeSnapshots");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeSnapshots,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DescribeSnapshots => onDirectoryService20150416DescribeSnapshots(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeSnapshots, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeSnapshots) onDirectoryService20150416DescribeSnapshots();
        else otherwise(Value);
    }
}
