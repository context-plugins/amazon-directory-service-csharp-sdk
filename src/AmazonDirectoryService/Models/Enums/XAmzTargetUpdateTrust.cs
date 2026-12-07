using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTrust>))]
public sealed class XAmzTargetUpdateTrust : OpenStringEnum<XAmzTargetUpdateTrust>
{
    private XAmzTargetUpdateTrust(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTrust DirectoryService20150416UpdateTrust = new(
        "DirectoryService_20150416.UpdateTrust");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416UpdateTrust,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416UpdateTrust => onDirectoryService20150416UpdateTrust(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416UpdateTrust, Action<string> otherwise)
    {
        if (this == DirectoryService20150416UpdateTrust) onDirectoryService20150416UpdateTrust();
        else otherwise(Value);
    }
}
