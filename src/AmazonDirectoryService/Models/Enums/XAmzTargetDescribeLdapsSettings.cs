using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLdapsSettings>))]
public sealed class XAmzTargetDescribeLdapsSettings : OpenStringEnum<XAmzTargetDescribeLdapsSettings>
{
    private XAmzTargetDescribeLdapsSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLdapsSettings DirectoryService20150416DescribeLdapsSettings = new(
        "DirectoryService_20150416.DescribeLDAPSSettings");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeLdapsSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeLdapsSettings => onDirectoryService20150416DescribeLdapsSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeLdapsSettings, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeLdapsSettings) onDirectoryService20150416DescribeLdapsSettings();
        else otherwise(Value);
    }
}
