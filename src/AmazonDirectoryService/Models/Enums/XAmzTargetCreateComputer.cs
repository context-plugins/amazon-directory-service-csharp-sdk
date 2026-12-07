using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateComputer>))]
public sealed class XAmzTargetCreateComputer : OpenStringEnum<XAmzTargetCreateComputer>
{
    private XAmzTargetCreateComputer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateComputer DirectoryService20150416CreateComputer = new(
        "DirectoryService_20150416.CreateComputer");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CreateComputer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416CreateComputer => onDirectoryService20150416CreateComputer(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CreateComputer, Action<string> otherwise)
    {
        if (this == DirectoryService20150416CreateComputer) onDirectoryService20150416CreateComputer();
        else otherwise(Value);
    }
}
