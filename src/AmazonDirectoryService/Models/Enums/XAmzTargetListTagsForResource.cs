using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource DirectoryService20150416ListTagsForResource = new(
        "DirectoryService_20150416.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416ListTagsForResource => onDirectoryService20150416ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416ListTagsForResource, Action<string> otherwise)
    {
        if (this == DirectoryService20150416ListTagsForResource) onDirectoryService20150416ListTagsForResource();
        else otherwise(Value);
    }
}
