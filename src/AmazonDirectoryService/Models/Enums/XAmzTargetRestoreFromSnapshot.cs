using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRestoreFromSnapshot>))]
public sealed class XAmzTargetRestoreFromSnapshot : OpenStringEnum<XAmzTargetRestoreFromSnapshot>
{
    private XAmzTargetRestoreFromSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRestoreFromSnapshot DirectoryService20150416RestoreFromSnapshot = new(
        "DirectoryService_20150416.RestoreFromSnapshot");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416RestoreFromSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416RestoreFromSnapshot => onDirectoryService20150416RestoreFromSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416RestoreFromSnapshot, Action<string> otherwise)
    {
        if (this == DirectoryService20150416RestoreFromSnapshot) onDirectoryService20150416RestoreFromSnapshot();
        else otherwise(Value);
    }
}
