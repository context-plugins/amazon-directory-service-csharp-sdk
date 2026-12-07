using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteConditionalForwarder>))]
public sealed class XAmzTargetDeleteConditionalForwarder : OpenStringEnum<XAmzTargetDeleteConditionalForwarder>
{
    private XAmzTargetDeleteConditionalForwarder(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteConditionalForwarder DirectoryService20150416DeleteConditionalForwarder = new(
        "DirectoryService_20150416.DeleteConditionalForwarder");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DeleteConditionalForwarder,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DeleteConditionalForwarder => onDirectoryService20150416DeleteConditionalForwarder(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DeleteConditionalForwarder, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DeleteConditionalForwarder) onDirectoryService20150416DeleteConditionalForwarder();
        else otherwise(Value);
    }
}
