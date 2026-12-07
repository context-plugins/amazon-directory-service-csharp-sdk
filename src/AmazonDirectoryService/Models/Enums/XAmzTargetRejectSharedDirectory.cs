using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRejectSharedDirectory>))]
public sealed class XAmzTargetRejectSharedDirectory : OpenStringEnum<XAmzTargetRejectSharedDirectory>
{
    private XAmzTargetRejectSharedDirectory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRejectSharedDirectory DirectoryService20150416RejectSharedDirectory = new(
        "DirectoryService_20150416.RejectSharedDirectory");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416RejectSharedDirectory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416RejectSharedDirectory => onDirectoryService20150416RejectSharedDirectory(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416RejectSharedDirectory, Action<string> otherwise)
    {
        if (this == DirectoryService20150416RejectSharedDirectory) onDirectoryService20150416RejectSharedDirectory();
        else otherwise(Value);
    }
}
