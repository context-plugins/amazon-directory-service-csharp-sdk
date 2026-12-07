using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLogSubscription>))]
public sealed class XAmzTargetDeleteLogSubscription : OpenStringEnum<XAmzTargetDeleteLogSubscription>
{
    private XAmzTargetDeleteLogSubscription(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLogSubscription DirectoryService20150416DeleteLogSubscription = new(
        "DirectoryService_20150416.DeleteLogSubscription");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DeleteLogSubscription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DeleteLogSubscription => onDirectoryService20150416DeleteLogSubscription(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DeleteLogSubscription, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DeleteLogSubscription) onDirectoryService20150416DeleteLogSubscription();
        else otherwise(Value);
    }
}
