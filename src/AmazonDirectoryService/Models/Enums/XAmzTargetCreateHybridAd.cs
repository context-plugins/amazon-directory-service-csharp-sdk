using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateHybridAd>))]
public sealed class XAmzTargetCreateHybridAd : OpenStringEnum<XAmzTargetCreateHybridAd>
{
    private XAmzTargetCreateHybridAd(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateHybridAd DirectoryService20150416CreateHybridAd = new(
        "DirectoryService_20150416.CreateHybridAD");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CreateHybridAd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416CreateHybridAd => onDirectoryService20150416CreateHybridAd(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CreateHybridAd, Action<string> otherwise)
    {
        if (this == DirectoryService20150416CreateHybridAd) onDirectoryService20150416CreateHybridAd();
        else otherwise(Value);
    }
}
