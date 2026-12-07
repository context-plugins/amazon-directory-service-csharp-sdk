using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddRegion>))]
public sealed class XAmzTargetAddRegion : OpenStringEnum<XAmzTargetAddRegion>
{
    private XAmzTargetAddRegion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddRegion DirectoryService20150416AddRegion = new(
        "DirectoryService_20150416.AddRegion");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416AddRegion, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416AddRegion => onDirectoryService20150416AddRegion(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416AddRegion, Action<string> otherwise)
    {
        if (this == DirectoryService20150416AddRegion) onDirectoryService20150416AddRegion();
        else otherwise(Value);
    }
}
