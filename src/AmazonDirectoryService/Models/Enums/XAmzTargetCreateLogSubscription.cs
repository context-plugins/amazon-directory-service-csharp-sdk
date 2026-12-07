using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateLogSubscription>))]
public sealed class XAmzTargetCreateLogSubscription : OpenStringEnum<XAmzTargetCreateLogSubscription>
{
    private XAmzTargetCreateLogSubscription(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateLogSubscription DirectoryService20150416CreateLogSubscription = new(
        "DirectoryService_20150416.CreateLogSubscription");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CreateLogSubscription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416CreateLogSubscription => onDirectoryService20150416CreateLogSubscription(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CreateLogSubscription, Action<string> otherwise)
    {
        if (this == DirectoryService20150416CreateLogSubscription) onDirectoryService20150416CreateLogSubscription();
        else otherwise(Value);
    }
}
