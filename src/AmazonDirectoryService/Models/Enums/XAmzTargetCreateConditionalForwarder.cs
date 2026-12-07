using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateConditionalForwarder>))]
public sealed class XAmzTargetCreateConditionalForwarder : OpenStringEnum<XAmzTargetCreateConditionalForwarder>
{
    private XAmzTargetCreateConditionalForwarder(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateConditionalForwarder DirectoryService20150416CreateConditionalForwarder = new(
        "DirectoryService_20150416.CreateConditionalForwarder");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CreateConditionalForwarder,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416CreateConditionalForwarder => onDirectoryService20150416CreateConditionalForwarder(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CreateConditionalForwarder, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416CreateConditionalForwarder) onDirectoryService20150416CreateConditionalForwarder();
        else otherwise(Value);
    }
}
