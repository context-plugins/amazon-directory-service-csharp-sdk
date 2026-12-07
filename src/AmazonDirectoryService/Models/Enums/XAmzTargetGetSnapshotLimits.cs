using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSnapshotLimits>))]
public sealed class XAmzTargetGetSnapshotLimits : OpenStringEnum<XAmzTargetGetSnapshotLimits>
{
    private XAmzTargetGetSnapshotLimits(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSnapshotLimits DirectoryService20150416GetSnapshotLimits = new(
        "DirectoryService_20150416.GetSnapshotLimits");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416GetSnapshotLimits,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416GetSnapshotLimits => onDirectoryService20150416GetSnapshotLimits(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416GetSnapshotLimits, Action<string> otherwise)
    {
        if (this == DirectoryService20150416GetSnapshotLimits) onDirectoryService20150416GetSnapshotLimits();
        else otherwise(Value);
    }
}
