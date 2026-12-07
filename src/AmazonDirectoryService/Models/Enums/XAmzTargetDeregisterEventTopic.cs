using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeregisterEventTopic>))]
public sealed class XAmzTargetDeregisterEventTopic : OpenStringEnum<XAmzTargetDeregisterEventTopic>
{
    private XAmzTargetDeregisterEventTopic(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeregisterEventTopic DirectoryService20150416DeregisterEventTopic = new(
        "DirectoryService_20150416.DeregisterEventTopic");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DeregisterEventTopic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DeregisterEventTopic => onDirectoryService20150416DeregisterEventTopic(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DeregisterEventTopic, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DeregisterEventTopic) onDirectoryService20150416DeregisterEventTopic();
        else otherwise(Value);
    }
}
