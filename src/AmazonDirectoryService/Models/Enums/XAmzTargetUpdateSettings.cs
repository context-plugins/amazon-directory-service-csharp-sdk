using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateSettings>))]
public sealed class XAmzTargetUpdateSettings : OpenStringEnum<XAmzTargetUpdateSettings>
{
    private XAmzTargetUpdateSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateSettings DirectoryService20150416UpdateSettings = new(
        "DirectoryService_20150416.UpdateSettings");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416UpdateSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416UpdateSettings => onDirectoryService20150416UpdateSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416UpdateSettings, Action<string> otherwise)
    {
        if (this == DirectoryService20150416UpdateSettings) onDirectoryService20150416UpdateSettings();
        else otherwise(Value);
    }
}
