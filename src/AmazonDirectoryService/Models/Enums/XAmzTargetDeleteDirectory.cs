using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDirectory>))]
public sealed class XAmzTargetDeleteDirectory : OpenStringEnum<XAmzTargetDeleteDirectory>
{
    private XAmzTargetDeleteDirectory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDirectory DirectoryService20150416DeleteDirectory = new(
        "DirectoryService_20150416.DeleteDirectory");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DeleteDirectory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DeleteDirectory => onDirectoryService20150416DeleteDirectory(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DeleteDirectory, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DeleteDirectory) onDirectoryService20150416DeleteDirectory();
        else otherwise(Value);
    }
}
