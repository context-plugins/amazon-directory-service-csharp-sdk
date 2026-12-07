using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCancelSchemaExtension>))]
public sealed class XAmzTargetCancelSchemaExtension : OpenStringEnum<XAmzTargetCancelSchemaExtension>
{
    private XAmzTargetCancelSchemaExtension(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCancelSchemaExtension DirectoryService20150416CancelSchemaExtension = new(
        "DirectoryService_20150416.CancelSchemaExtension");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CancelSchemaExtension,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416CancelSchemaExtension => onDirectoryService20150416CancelSchemaExtension(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CancelSchemaExtension, Action<string> otherwise)
    {
        if (this == DirectoryService20150416CancelSchemaExtension) onDirectoryService20150416CancelSchemaExtension();
        else otherwise(Value);
    }
}
