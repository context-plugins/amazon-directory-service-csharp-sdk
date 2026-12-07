using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSettings>))]
public sealed class XAmzTargetDescribeSettings : OpenStringEnum<XAmzTargetDescribeSettings>
{
    private XAmzTargetDescribeSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSettings DirectoryService20150416DescribeSettings = new(
        "DirectoryService_20150416.DescribeSettings");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DescribeSettings => onDirectoryService20150416DescribeSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeSettings, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeSettings) onDirectoryService20150416DescribeSettings();
        else otherwise(Value);
    }
}
