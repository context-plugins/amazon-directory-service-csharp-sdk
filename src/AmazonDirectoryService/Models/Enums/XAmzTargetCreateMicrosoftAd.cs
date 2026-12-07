using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateMicrosoftAd>))]
public sealed class XAmzTargetCreateMicrosoftAd : OpenStringEnum<XAmzTargetCreateMicrosoftAd>
{
    private XAmzTargetCreateMicrosoftAd(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateMicrosoftAd DirectoryService20150416CreateMicrosoftAd = new(
        "DirectoryService_20150416.CreateMicrosoftAD");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416CreateMicrosoftAd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416CreateMicrosoftAd => onDirectoryService20150416CreateMicrosoftAd(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416CreateMicrosoftAd, Action<string> otherwise)
    {
        if (this == DirectoryService20150416CreateMicrosoftAd) onDirectoryService20150416CreateMicrosoftAd();
        else otherwise(Value);
    }
}
