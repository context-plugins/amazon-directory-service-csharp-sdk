using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddIpRoutes>))]
public sealed class XAmzTargetAddIpRoutes : OpenStringEnum<XAmzTargetAddIpRoutes>
{
    private XAmzTargetAddIpRoutes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddIpRoutes DirectoryService20150416AddIpRoutes = new(
        "DirectoryService_20150416.AddIpRoutes");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416AddIpRoutes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416AddIpRoutes => onDirectoryService20150416AddIpRoutes(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416AddIpRoutes, Action<string> otherwise)
    {
        if (this == DirectoryService20150416AddIpRoutes) onDirectoryService20150416AddIpRoutes();
        else otherwise(Value);
    }
}
