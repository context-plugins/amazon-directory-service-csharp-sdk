using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateHybridAd>))]
public sealed class XAmzTargetUpdateHybridAd : OpenStringEnum<XAmzTargetUpdateHybridAd>
{
    private XAmzTargetUpdateHybridAd(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateHybridAd DirectoryService20150416UpdateHybridAd = new(
        "DirectoryService_20150416.UpdateHybridAD");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416UpdateHybridAd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416UpdateHybridAd => onDirectoryService20150416UpdateHybridAd(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416UpdateHybridAd, Action<string> otherwise)
    {
        if (this == DirectoryService20150416UpdateHybridAd) onDirectoryService20150416UpdateHybridAd();
        else otherwise(Value);
    }
}
