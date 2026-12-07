using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The scope of the AD group. For details, see Active Directory security groups
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupScopeGroup>))]
public sealed class GroupScopeGroup : OpenStringEnum<GroupScopeGroup>
{
    private GroupScopeGroup(string value) : base(value)
    {
    }

    public static readonly GroupScopeGroup DomainLocal = new("DomainLocal");

    public static readonly GroupScopeGroup Global = new("Global");

    public static readonly GroupScopeGroup Universal = new("Universal");

    public static readonly GroupScopeGroup BuiltinLocal = new("BuiltinLocal");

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
