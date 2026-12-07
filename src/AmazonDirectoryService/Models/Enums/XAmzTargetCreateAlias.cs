using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateAlias>))]
public sealed class XAmzTargetCreateAlias : OpenStringEnum<XAmzTargetCreateAlias>
{
    private XAmzTargetCreateAlias(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateAlias DirectoryService20150416CreateAlias = new(
        "DirectoryService_20150416.CreateAlias");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CreateAlias,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416CreateAlias => onDirectoryService20150416CreateAlias(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CreateAlias, Action<string> otherwise)
    {
        if (this == DirectoryService20150416CreateAlias) onDirectoryService20150416CreateAlias();
        else otherwise(Value);
    }
}
