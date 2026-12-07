using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListIpRoutes>))]
public sealed class XAmzTargetListIpRoutes : OpenStringEnum<XAmzTargetListIpRoutes>
{
    private XAmzTargetListIpRoutes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListIpRoutes DirectoryService20150416ListIpRoutes = new(
        "DirectoryService_20150416.ListIpRoutes");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416ListIpRoutes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416ListIpRoutes => onDirectoryService20150416ListIpRoutes(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416ListIpRoutes, Action<string> otherwise)
    {
        if (this == DirectoryService20150416ListIpRoutes) onDirectoryService20150416ListIpRoutes();
        else otherwise(Value);
    }
}
