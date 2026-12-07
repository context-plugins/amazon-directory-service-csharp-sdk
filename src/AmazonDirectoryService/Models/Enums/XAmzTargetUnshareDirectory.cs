using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUnshareDirectory>))]
public sealed class XAmzTargetUnshareDirectory : OpenStringEnum<XAmzTargetUnshareDirectory>
{
    private XAmzTargetUnshareDirectory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUnshareDirectory DirectoryService20150416UnshareDirectory = new(
        "DirectoryService_20150416.UnshareDirectory");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416UnshareDirectory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416UnshareDirectory => onDirectoryService20150416UnshareDirectory(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416UnshareDirectory, Action<string> otherwise)
    {
        if (this == DirectoryService20150416UnshareDirectory) onDirectoryService20150416UnshareDirectory();
        else otherwise(Value);
    }
}
