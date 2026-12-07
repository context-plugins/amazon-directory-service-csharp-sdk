using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateDirectory>))]
public sealed class XAmzTargetCreateDirectory : OpenStringEnum<XAmzTargetCreateDirectory>
{
    private XAmzTargetCreateDirectory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateDirectory DirectoryService20150416CreateDirectory = new(
        "DirectoryService_20150416.CreateDirectory");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CreateDirectory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416CreateDirectory => onDirectoryService20150416CreateDirectory(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CreateDirectory, Action<string> otherwise)
    {
        if (this == DirectoryService20150416CreateDirectory) onDirectoryService20150416CreateDirectory();
        else otherwise(Value);
    }
}
