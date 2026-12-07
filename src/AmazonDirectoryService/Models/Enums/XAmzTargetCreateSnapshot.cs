using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateSnapshot>))]
public sealed class XAmzTargetCreateSnapshot : OpenStringEnum<XAmzTargetCreateSnapshot>
{
    private XAmzTargetCreateSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateSnapshot DirectoryService20150416CreateSnapshot = new(
        "DirectoryService_20150416.CreateSnapshot");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CreateSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416CreateSnapshot => onDirectoryService20150416CreateSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CreateSnapshot, Action<string> otherwise)
    {
        if (this == DirectoryService20150416CreateSnapshot) onDirectoryService20150416CreateSnapshot();
        else otherwise(Value);
    }
}
