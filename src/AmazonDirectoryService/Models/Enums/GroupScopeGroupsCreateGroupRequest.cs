using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The scope of the AD group. For details, see Active Directory security group scope.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupScopeGroupsCreateGroupRequest>))]
public sealed class GroupScopeGroupsCreateGroupRequest : OpenStringEnum<GroupScopeGroupsCreateGroupRequest>
{
    private GroupScopeGroupsCreateGroupRequest(string value) : base(value)
    {
    }

    public static readonly GroupScopeGroupsCreateGroupRequest DomainLocal = new("DomainLocal");

    public static readonly GroupScopeGroupsCreateGroupRequest Global = new("Global");

    public static readonly GroupScopeGroupsCreateGroupRequest Universal = new("Universal");

    public static readonly GroupScopeGroupsCreateGroupRequest BuiltinLocal = new("BuiltinLocal");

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
