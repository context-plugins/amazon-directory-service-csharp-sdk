using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDirectorySetup>))]
public sealed class XAmzTargetUpdateDirectorySetup : OpenStringEnum<XAmzTargetUpdateDirectorySetup>
{
    private XAmzTargetUpdateDirectorySetup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDirectorySetup DirectoryService20150416UpdateDirectorySetup = new(
        "DirectoryService_20150416.UpdateDirectorySetup");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416UpdateDirectorySetup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416UpdateDirectorySetup => onDirectoryService20150416UpdateDirectorySetup(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416UpdateDirectorySetup, Action<string> otherwise)
    {
        if (this == DirectoryService20150416UpdateDirectorySetup) onDirectoryService20150416UpdateDirectorySetup();
        else otherwise(Value);
    }
}
