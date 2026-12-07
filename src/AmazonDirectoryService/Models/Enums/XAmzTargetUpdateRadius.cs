using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateRadius>))]
public sealed class XAmzTargetUpdateRadius : OpenStringEnum<XAmzTargetUpdateRadius>
{
    private XAmzTargetUpdateRadius(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateRadius DirectoryService20150416UpdateRadius = new(
        "DirectoryService_20150416.UpdateRadius");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416UpdateRadius,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416UpdateRadius => onDirectoryService20150416UpdateRadius(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416UpdateRadius, Action<string> otherwise)
    {
        if (this == DirectoryService20150416UpdateRadius) onDirectoryService20150416UpdateRadius();
        else otherwise(Value);
    }
}
