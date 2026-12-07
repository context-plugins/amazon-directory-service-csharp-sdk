using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveTagsFromResource>))]
public sealed class XAmzTargetRemoveTagsFromResource : OpenStringEnum<XAmzTargetRemoveTagsFromResource>
{
    private XAmzTargetRemoveTagsFromResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveTagsFromResource DirectoryService20150416RemoveTagsFromResource = new(
        "DirectoryService_20150416.RemoveTagsFromResource");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416RemoveTagsFromResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416RemoveTagsFromResource => onDirectoryService20150416RemoveTagsFromResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416RemoveTagsFromResource, Action<string> otherwise)
    {
        if (this == DirectoryService20150416RemoveTagsFromResource) onDirectoryService20150416RemoveTagsFromResource();
        else otherwise(Value);
    }
}
