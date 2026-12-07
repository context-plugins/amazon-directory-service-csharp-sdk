using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetVerifyTrust>))]
public sealed class XAmzTargetVerifyTrust : OpenStringEnum<XAmzTargetVerifyTrust>
{
    private XAmzTargetVerifyTrust(string value) : base(value)
    {
    }

    public static readonly XAmzTargetVerifyTrust DirectoryService20150416VerifyTrust = new(
        "DirectoryService_20150416.VerifyTrust");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416VerifyTrust,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416VerifyTrust => onDirectoryService20150416VerifyTrust(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416VerifyTrust, Action<string> otherwise)
    {
        if (this == DirectoryService20150416VerifyTrust) onDirectoryService20150416VerifyTrust();
        else otherwise(Value);
    }
}
