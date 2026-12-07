using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDirectoryLimits>))]
public sealed class XAmzTargetGetDirectoryLimits : OpenStringEnum<XAmzTargetGetDirectoryLimits>
{
    private XAmzTargetGetDirectoryLimits(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDirectoryLimits DirectoryService20150416GetDirectoryLimits = new(
        "DirectoryService_20150416.GetDirectoryLimits");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416GetDirectoryLimits,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416GetDirectoryLimits => onDirectoryService20150416GetDirectoryLimits(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416GetDirectoryLimits, Action<string> otherwise)
    {
        if (this == DirectoryService20150416GetDirectoryLimits) onDirectoryService20150416GetDirectoryLimits();
        else otherwise(Value);
    }
}
