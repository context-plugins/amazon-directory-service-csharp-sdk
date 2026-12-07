using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableSso>))]
public sealed class XAmzTargetDisableSso : OpenStringEnum<XAmzTargetDisableSso>
{
    private XAmzTargetDisableSso(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableSso DirectoryService20150416DisableSso = new(
        "DirectoryService_20150416.DisableSso");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DisableSso,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DisableSso => onDirectoryService20150416DisableSso(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DisableSso, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DisableSso) onDirectoryService20150416DisableSso();
        else otherwise(Value);
    }
}
