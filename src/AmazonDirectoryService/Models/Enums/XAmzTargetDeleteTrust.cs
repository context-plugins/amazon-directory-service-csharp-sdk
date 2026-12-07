using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteTrust>))]
public sealed class XAmzTargetDeleteTrust : OpenStringEnum<XAmzTargetDeleteTrust>
{
    private XAmzTargetDeleteTrust(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteTrust DirectoryService20150416DeleteTrust = new(
        "DirectoryService_20150416.DeleteTrust");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DeleteTrust,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DeleteTrust => onDirectoryService20150416DeleteTrust(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DeleteTrust, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DeleteTrust) onDirectoryService20150416DeleteTrust();
        else otherwise(Value);
    }
}
