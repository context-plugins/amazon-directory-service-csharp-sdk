using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDirectoryServiceAwsDirectoryServiceApi>))]
public sealed class XAmzTargetAwsDirectoryServiceAwsDirectoryServiceApi : OpenStringEnum<XAmzTargetAwsDirectoryServiceAwsDirectoryServiceApi>
{
    private XAmzTargetAwsDirectoryServiceAwsDirectoryServiceApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDirectoryServiceAwsDirectoryServiceApi DirectoryService20150416AcceptSharedDirectory = new(
        "DirectoryService_20150416.AcceptSharedDirectory");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416AcceptSharedDirectory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416AcceptSharedDirectory => onDirectoryService20150416AcceptSharedDirectory(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416AcceptSharedDirectory, Action<string> otherwise)
    {
        if (this == DirectoryService20150416AcceptSharedDirectory) onDirectoryService20150416AcceptSharedDirectory();
        else otherwise(Value);
    }
}
