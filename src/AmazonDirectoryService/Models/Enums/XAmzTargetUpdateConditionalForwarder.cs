using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateConditionalForwarder>))]
public sealed class XAmzTargetUpdateConditionalForwarder : OpenStringEnum<XAmzTargetUpdateConditionalForwarder>
{
    private XAmzTargetUpdateConditionalForwarder(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateConditionalForwarder DirectoryService20150416UpdateConditionalForwarder = new(
        "DirectoryService_20150416.UpdateConditionalForwarder");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416UpdateConditionalForwarder,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416UpdateConditionalForwarder => onDirectoryService20150416UpdateConditionalForwarder(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416UpdateConditionalForwarder, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416UpdateConditionalForwarder) onDirectoryService20150416UpdateConditionalForwarder();
        else otherwise(Value);
    }
}
