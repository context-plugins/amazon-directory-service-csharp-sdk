using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The AD group type. For details, see Active Directory security group type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupType>))]
public sealed class GroupType : OpenStringEnum<GroupType>
{
    private GroupType(string value) : base(value)
    {
    }

    public static readonly GroupType Distribution = new("Distribution");

    public static readonly GroupType Security = new("Security");

    public TResult Match<TResult>(Func<TResult> onDistribution,
        Func<TResult> onSecurity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Distribution => onDistribution(),
            _ when this == Security => onSecurity(),
            _ => otherwise(Value)
        };

    public void Match(Action onDistribution, Action onSecurity, Action<string> otherwise)
    {
        if (this == Distribution) onDistribution();
        else if (this == Security) onSecurity();
        else otherwise(Value);
    }
}
