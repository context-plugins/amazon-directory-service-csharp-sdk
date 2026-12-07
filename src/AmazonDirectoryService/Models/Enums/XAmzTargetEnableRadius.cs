using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableRadius>))]
public sealed class XAmzTargetEnableRadius : OpenStringEnum<XAmzTargetEnableRadius>
{
    private XAmzTargetEnableRadius(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableRadius DirectoryService20150416EnableRadius = new(
        "DirectoryService_20150416.EnableRadius");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416EnableRadius,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416EnableRadius => onDirectoryService20150416EnableRadius(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416EnableRadius, Action<string> otherwise)
    {
        if (this == DirectoryService20150416EnableRadius) onDirectoryService20150416EnableRadius();
        else otherwise(Value);
    }
}
