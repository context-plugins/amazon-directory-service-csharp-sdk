using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveRegion>))]
public sealed class XAmzTargetRemoveRegion : OpenStringEnum<XAmzTargetRemoveRegion>
{
    private XAmzTargetRemoveRegion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveRegion DirectoryService20150416RemoveRegion = new(
        "DirectoryService_20150416.RemoveRegion");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416RemoveRegion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416RemoveRegion => onDirectoryService20150416RemoveRegion(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416RemoveRegion, Action<string> otherwise)
    {
        if (this == DirectoryService20150416RemoveRegion) onDirectoryService20150416RemoveRegion();
        else otherwise(Value);
    }
}
