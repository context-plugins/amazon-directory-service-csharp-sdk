using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableDirectoryDataAccess>))]
public sealed class XAmzTargetDisableDirectoryDataAccess : OpenStringEnum<XAmzTargetDisableDirectoryDataAccess>
{
    private XAmzTargetDisableDirectoryDataAccess(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableDirectoryDataAccess DirectoryService20150416DisableDirectoryDataAccess = new(
        "DirectoryService_20150416.DisableDirectoryDataAccess");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DisableDirectoryDataAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DisableDirectoryDataAccess => onDirectoryService20150416DisableDirectoryDataAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DisableDirectoryDataAccess, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DisableDirectoryDataAccess) onDirectoryService20150416DisableDirectoryDataAccess();
        else otherwise(Value);
    }
}
