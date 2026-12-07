using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeClientAuthenticationSettings>))]
public sealed class XAmzTargetDescribeClientAuthenticationSettings : OpenStringEnum<XAmzTargetDescribeClientAuthenticationSettings>
{
    private XAmzTargetDescribeClientAuthenticationSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeClientAuthenticationSettings DirectoryService20150416DescribeClientAuthenticationSettings = new(
        "DirectoryService_20150416.DescribeClientAuthenticationSettings");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeClientAuthenticationSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeClientAuthenticationSettings => onDirectoryService20150416DescribeClientAuthenticationSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeClientAuthenticationSettings, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DescribeClientAuthenticationSettings) onDirectoryService20150416DescribeClientAuthenticationSettings();
        else otherwise(Value);
    }
}
