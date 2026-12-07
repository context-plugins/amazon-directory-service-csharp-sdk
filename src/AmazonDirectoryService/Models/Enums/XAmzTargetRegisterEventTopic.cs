using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterEventTopic>))]
public sealed class XAmzTargetRegisterEventTopic : OpenStringEnum<XAmzTargetRegisterEventTopic>
{
    private XAmzTargetRegisterEventTopic(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterEventTopic DirectoryService20150416RegisterEventTopic = new(
        "DirectoryService_20150416.RegisterEventTopic");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416RegisterEventTopic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416RegisterEventTopic => onDirectoryService20150416RegisterEventTopic(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416RegisterEventTopic, Action<string> otherwise)
    {
        if (this == DirectoryService20150416RegisterEventTopic) onDirectoryService20150416RegisterEventTopic();
        else otherwise(Value);
    }
}
