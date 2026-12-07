using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The type of update to perform on the directory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateTypeUpdateDirectorySetupRequest>))]
public sealed class UpdateTypeUpdateDirectorySetupRequest : OpenStringEnum<UpdateTypeUpdateDirectorySetupRequest>
{
    private UpdateTypeUpdateDirectorySetupRequest(string value) : base(value)
    {
    }

    public static readonly UpdateTypeUpdateDirectorySetupRequest Os = new("OS");

    public static readonly UpdateTypeUpdateDirectorySetupRequest Network = new("NETWORK");

    public static readonly UpdateTypeUpdateDirectorySetupRequest Size = new("SIZE");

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
