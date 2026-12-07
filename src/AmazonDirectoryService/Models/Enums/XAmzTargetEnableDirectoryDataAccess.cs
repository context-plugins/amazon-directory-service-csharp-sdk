using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableDirectoryDataAccess>))]
public sealed class XAmzTargetEnableDirectoryDataAccess : OpenStringEnum<XAmzTargetEnableDirectoryDataAccess>
{
    private XAmzTargetEnableDirectoryDataAccess(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableDirectoryDataAccess DirectoryService20150416EnableDirectoryDataAccess = new(
        "DirectoryService_20150416.EnableDirectoryDataAccess");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416EnableDirectoryDataAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416EnableDirectoryDataAccess => onDirectoryService20150416EnableDirectoryDataAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416EnableDirectoryDataAccess, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416EnableDirectoryDataAccess) onDirectoryService20150416EnableDirectoryDataAccess();
        else otherwise(Value);
    }
}
