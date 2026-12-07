using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The scope of the AD group. For details, see Active Directory security groups.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupScope>))]
public sealed class GroupScope : OpenStringEnum<GroupScope>
{
    private GroupScope(string value) : base(value)
    {
    }

    public static readonly GroupScope DomainLocal = new("DomainLocal");

    public static readonly GroupScope Global = new("Global");

    public static readonly GroupScope Universal = new("Universal");

    public static readonly GroupScope BuiltinLocal = new("BuiltinLocal");

    public TResult Match<TResult>(Func<TResult> onDomainLocal,
        Func<TResult> onGlobal,
        Func<TResult> onUniversal,
        Func<TResult> onBuiltinLocal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DomainLocal => onDomainLocal(),
            _ when this == Global => onGlobal(),
            _ when this == Universal => onUniversal(),
            _ when this == BuiltinLocal => onBuiltinLocal(),
            _ => otherwise(Value)
        };

    public void Match(Action onDomainLocal,
        Action onGlobal,
        Action onUniversal,
        Action onBuiltinLocal,
        Action<string> otherwise)
    {
        if (this == DomainLocal) onDomainLocal();
        else if (this == Global) onGlobal();
        else if (this == Universal) onUniversal();
        else if (this == BuiltinLocal) onBuiltinLocal();
        else otherwise(Value);
    }
}
