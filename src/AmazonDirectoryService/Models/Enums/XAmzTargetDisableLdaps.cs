using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableLdaps>))]
public sealed class XAmzTargetDisableLdaps : OpenStringEnum<XAmzTargetDisableLdaps>
{
    private XAmzTargetDisableLdaps(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableLdaps DirectoryService20150416DisableLdaps = new(
        "DirectoryService_20150416.DisableLDAPS");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DisableLdaps,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DisableLdaps => onDirectoryService20150416DisableLdaps(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DisableLdaps, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DisableLdaps) onDirectoryService20150416DisableLdaps();
        else otherwise(Value);
    }
}
