using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateTrust>))]
public sealed class XAmzTargetCreateTrust : OpenStringEnum<XAmzTargetCreateTrust>
{
    private XAmzTargetCreateTrust(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateTrust DirectoryService20150416CreateTrust = new(
        "DirectoryService_20150416.CreateTrust");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CreateTrust,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416CreateTrust => onDirectoryService20150416CreateTrust(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CreateTrust, Action<string> otherwise)
    {
        if (this == DirectoryService20150416CreateTrust) onDirectoryService20150416CreateTrust();
        else otherwise(Value);
    }
}
