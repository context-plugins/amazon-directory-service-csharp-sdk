using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartSchemaExtension>))]
public sealed class XAmzTargetStartSchemaExtension : OpenStringEnum<XAmzTargetStartSchemaExtension>
{
    private XAmzTargetStartSchemaExtension(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartSchemaExtension DirectoryService20150416StartSchemaExtension = new(
        "DirectoryService_20150416.StartSchemaExtension");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416StartSchemaExtension,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416StartSchemaExtension => onDirectoryService20150416StartSchemaExtension(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416StartSchemaExtension, Action<string> otherwise)
    {
        if (this == DirectoryService20150416StartSchemaExtension) onDirectoryService20150416StartSchemaExtension();
        else otherwise(Value);
    }
}
