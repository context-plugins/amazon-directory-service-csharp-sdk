using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The directory type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDirectoryDescription>))]
public sealed class TypeDirectoryDescription : OpenStringEnum<TypeDirectoryDescription>
{
    private TypeDirectoryDescription(string value) : base(value)
    {
    }

    public static readonly TypeDirectoryDescription SimpleAd = new("SimpleAD");

    public static readonly TypeDirectoryDescription AdConnector = new("ADConnector");

    public static readonly TypeDirectoryDescription MicrosoftAd = new("MicrosoftAD");

    public static readonly TypeDirectoryDescription SharedMicrosoftAd = new("SharedMicrosoftAD");

    public TResult Match<TResult>(Func<TResult> onSimpleAd,
        Func<TResult> onAdConnector,
        Func<TResult> onMicrosoftAd,
        Func<TResult> onSharedMicrosoftAd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SimpleAd => onSimpleAd(),
            _ when this == AdConnector => onAdConnector(),
            _ when this == MicrosoftAd => onMicrosoftAd(),
            _ when this == SharedMicrosoftAd => onSharedMicrosoftAd(),
            _ => otherwise(Value)
        };

    public void Match(Action onSimpleAd,
        Action onAdConnector,
        Action onMicrosoftAd,
        Action onSharedMicrosoftAd,
        Action<string> otherwise)
    {
        if (this == SimpleAd) onSimpleAd();
        else if (this == AdConnector) onAdConnector();
        else if (this == MicrosoftAd) onMicrosoftAd();
        else if (this == SharedMicrosoftAd) onSharedMicrosoftAd();
        else otherwise(Value);
    }
}
