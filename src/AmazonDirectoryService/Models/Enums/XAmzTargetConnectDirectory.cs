using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetConnectDirectory>))]
public sealed class XAmzTargetConnectDirectory : OpenStringEnum<XAmzTargetConnectDirectory>
{
    private XAmzTargetConnectDirectory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetConnectDirectory DirectoryService20150416ConnectDirectory = new(
        "DirectoryService_20150416.ConnectDirectory");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416ConnectDirectory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416ConnectDirectory => onDirectoryService20150416ConnectDirectory(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416ConnectDirectory, Action<string> otherwise)
    {
        if (this == DirectoryService20150416ConnectDirectory) onDirectoryService20150416ConnectDirectory();
        else otherwise(Value);
    }
}
