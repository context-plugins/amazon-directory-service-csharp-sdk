using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableSso>))]
public sealed class XAmzTargetEnableSso : OpenStringEnum<XAmzTargetEnableSso>
{
    private XAmzTargetEnableSso(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableSso DirectoryService20150416EnableSso = new(
        "DirectoryService_20150416.EnableSso");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416EnableSso, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416EnableSso => onDirectoryService20150416EnableSso(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416EnableSso, Action<string> otherwise)
    {
        if (this == DirectoryService20150416EnableSso) onDirectoryService20150416EnableSso();
        else otherwise(Value);
    }
}
