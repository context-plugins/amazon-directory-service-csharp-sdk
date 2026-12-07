using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddTagsToResource>))]
public sealed class XAmzTargetAddTagsToResource : OpenStringEnum<XAmzTargetAddTagsToResource>
{
    private XAmzTargetAddTagsToResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddTagsToResource DirectoryService20150416AddTagsToResource = new(
        "DirectoryService_20150416.AddTagsToResource");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416AddTagsToResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416AddTagsToResource => onDirectoryService20150416AddTagsToResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416AddTagsToResource, Action<string> otherwise)
    {
        if (this == DirectoryService20150416AddTagsToResource) onDirectoryService20150416AddTagsToResource();
        else otherwise(Value);
    }
}
