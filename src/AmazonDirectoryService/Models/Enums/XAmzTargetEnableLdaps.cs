using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableLdaps>))]
public sealed class XAmzTargetEnableLdaps : OpenStringEnum<XAmzTargetEnableLdaps>
{
    private XAmzTargetEnableLdaps(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableLdaps DirectoryService20150416EnableLdaps = new(
        "DirectoryService_20150416.EnableLDAPS");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416EnableLdaps,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416EnableLdaps => onDirectoryService20150416EnableLdaps(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416EnableLdaps, Action<string> otherwise)
    {
        if (this == DirectoryService20150416EnableLdaps) onDirectoryService20150416EnableLdaps();
        else otherwise(Value);
    }
}
