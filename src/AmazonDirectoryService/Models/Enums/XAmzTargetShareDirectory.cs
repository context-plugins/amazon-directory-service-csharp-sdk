using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetShareDirectory>))]
public sealed class XAmzTargetShareDirectory : OpenStringEnum<XAmzTargetShareDirectory>
{
    private XAmzTargetShareDirectory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetShareDirectory DirectoryService20150416ShareDirectory = new(
        "DirectoryService_20150416.ShareDirectory");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416ShareDirectory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416ShareDirectory => onDirectoryService20150416ShareDirectory(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416ShareDirectory, Action<string> otherwise)
    {
        if (this == DirectoryService20150416ShareDirectory) onDirectoryService20150416ShareDirectory();
        else otherwise(Value);
    }
}
