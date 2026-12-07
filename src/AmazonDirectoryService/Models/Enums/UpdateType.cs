using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The type of updates you want to describe for the directory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateType>))]
public sealed class UpdateType : OpenStringEnum<UpdateType>
{
    private UpdateType(string value) : base(value)
    {
    }

    public static readonly UpdateType Os = new("OS");

    public static readonly UpdateType Network = new("NETWORK");

    public static readonly UpdateType Size = new("SIZE");

    public TResult Match<TResult>(Func<TResult> onOs,
        Func<TResult> onNetwork,
        Func<TResult> onSize,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Os => onOs(),
            _ when this == Network => onNetwork(),
            _ when this == Size => onSize(),
            _ => otherwise(Value)
        };

    public void Match(Action onOs, Action onNetwork, Action onSize, Action<string> otherwise)
    {
        if (this == Os) onOs();
        else if (this == Network) onNetwork();
        else if (this == Size) onSize();
        else otherwise(Value);
    }
}
