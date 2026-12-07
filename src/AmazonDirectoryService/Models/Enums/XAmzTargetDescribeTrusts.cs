using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTrusts>))]
public sealed class XAmzTargetDescribeTrusts : OpenStringEnum<XAmzTargetDescribeTrusts>
{
    private XAmzTargetDescribeTrusts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTrusts DirectoryService20150416DescribeTrusts = new(
        "DirectoryService_20150416.DescribeTrusts");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeTrusts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DescribeTrusts => onDirectoryService20150416DescribeTrusts(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeTrusts, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeTrusts) onDirectoryService20150416DescribeTrusts();
        else otherwise(Value);
    }
}
