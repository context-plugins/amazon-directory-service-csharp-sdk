using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveIpRoutes>))]
public sealed class XAmzTargetRemoveIpRoutes : OpenStringEnum<XAmzTargetRemoveIpRoutes>
{
    private XAmzTargetRemoveIpRoutes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveIpRoutes DirectoryService20150416RemoveIpRoutes = new(
        "DirectoryService_20150416.RemoveIpRoutes");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416RemoveIpRoutes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416RemoveIpRoutes => onDirectoryService20150416RemoveIpRoutes(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416RemoveIpRoutes, Action<string> otherwise)
    {
        if (this == DirectoryService20150416RemoveIpRoutes) onDirectoryService20150416RemoveIpRoutes();
        else otherwise(Value);
    }
}
