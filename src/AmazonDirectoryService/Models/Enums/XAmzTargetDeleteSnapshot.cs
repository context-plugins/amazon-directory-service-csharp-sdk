using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteSnapshot>))]
public sealed class XAmzTargetDeleteSnapshot : OpenStringEnum<XAmzTargetDeleteSnapshot>
{
    private XAmzTargetDeleteSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteSnapshot DirectoryService20150416DeleteSnapshot = new(
        "DirectoryService_20150416.DeleteSnapshot");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DeleteSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DeleteSnapshot => onDirectoryService20150416DeleteSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DeleteSnapshot, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DeleteSnapshot) onDirectoryService20150416DeleteSnapshot();
        else otherwise(Value);
    }
}
