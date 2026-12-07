using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLogSubscriptions>))]
public sealed class XAmzTargetListLogSubscriptions : OpenStringEnum<XAmzTargetListLogSubscriptions>
{
    private XAmzTargetListLogSubscriptions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLogSubscriptions DirectoryService20150416ListLogSubscriptions = new(
        "DirectoryService_20150416.ListLogSubscriptions");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416ListLogSubscriptions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416ListLogSubscriptions => onDirectoryService20150416ListLogSubscriptions(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416ListLogSubscriptions, Action<string> otherwise)
    {
        if (this == DirectoryService20150416ListLogSubscriptions) onDirectoryService20150416ListLogSubscriptions();
        else otherwise(Value);
    }
}
