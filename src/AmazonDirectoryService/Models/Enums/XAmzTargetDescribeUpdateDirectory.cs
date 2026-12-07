using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeUpdateDirectory>))]
public sealed class XAmzTargetDescribeUpdateDirectory : OpenStringEnum<XAmzTargetDescribeUpdateDirectory>
{
    private XAmzTargetDescribeUpdateDirectory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeUpdateDirectory DirectoryService20150416DescribeUpdateDirectory = new(
        "DirectoryService_20150416.DescribeUpdateDirectory");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeUpdateDirectory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeUpdateDirectory => onDirectoryService20150416DescribeUpdateDirectory(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeUpdateDirectory, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DescribeUpdateDirectory) onDirectoryService20150416DescribeUpdateDirectory();
        else otherwise(Value);
    }
}
