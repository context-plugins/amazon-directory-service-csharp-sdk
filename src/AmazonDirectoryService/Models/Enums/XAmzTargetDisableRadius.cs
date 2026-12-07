using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableRadius>))]
public sealed class XAmzTargetDisableRadius : OpenStringEnum<XAmzTargetDisableRadius>
{
    private XAmzTargetDisableRadius(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableRadius DirectoryService20150416DisableRadius = new(
        "DirectoryService_20150416.DisableRadius");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DisableRadius,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DisableRadius => onDirectoryService20150416DisableRadius(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DisableRadius, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DisableRadius) onDirectoryService20150416DisableRadius();
        else otherwise(Value);
    }
}
