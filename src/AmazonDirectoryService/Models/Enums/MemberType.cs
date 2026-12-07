using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The AD type of the member object.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MemberType>))]
public sealed class MemberType : OpenStringEnum<MemberType>
{
    private MemberType(string value) : base(value)
    {
    }

    public static readonly MemberType User = new("USER");

    public static readonly MemberType Group = new("GROUP");

    public static readonly MemberType Computer = new("COMPUTER");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onGroup,
        Func<TResult> onComputer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Group => onGroup(),
            _ when this == Computer => onComputer(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onGroup, Action onComputer, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Group) onGroup();
        else if (this == Computer) onComputer();
        else otherwise(Value);
    }
}
