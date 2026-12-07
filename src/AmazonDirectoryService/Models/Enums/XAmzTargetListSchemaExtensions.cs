using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSchemaExtensions>))]
public sealed class XAmzTargetListSchemaExtensions : OpenStringEnum<XAmzTargetListSchemaExtensions>
{
    private XAmzTargetListSchemaExtensions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSchemaExtensions DirectoryService20150416ListSchemaExtensions = new(
        "DirectoryService_20150416.ListSchemaExtensions");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416ListSchemaExtensions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416ListSchemaExtensions => onDirectoryService20150416ListSchemaExtensions(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416ListSchemaExtensions, Action<string> otherwise)
    {
        if (this == DirectoryService20150416ListSchemaExtensions) onDirectoryService20150416ListSchemaExtensions();
        else otherwise(Value);
    }
}
