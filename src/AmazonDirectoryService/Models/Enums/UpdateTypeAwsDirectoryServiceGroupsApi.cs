using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The type of update to be performed. If no value exists for the attribute, use ADD. Otherwise, use REPLACE to change an attribute value or REMOVE to clear the attribute value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateTypeAwsDirectoryServiceGroupsApi>))]
public sealed class UpdateTypeAwsDirectoryServiceGroupsApi : OpenStringEnum<UpdateTypeAwsDirectoryServiceGroupsApi>
{
    private UpdateTypeAwsDirectoryServiceGroupsApi(string value) : base(value)
    {
    }

    public static readonly UpdateTypeAwsDirectoryServiceGroupsApi Add = new("ADD");

    public static readonly UpdateTypeAwsDirectoryServiceGroupsApi Replace = new("REPLACE");

    public static readonly UpdateTypeAwsDirectoryServiceGroupsApi Remove = new("REMOVE");

    public TResult Match<TResult>(Func<TResult> onAdd,
        Func<TResult> onReplace,
        Func<TResult> onRemove,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Add => onAdd(),
            _ when this == Replace => onReplace(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdd, Action onReplace, Action onRemove, Action<string> otherwise)
    {
        if (this == Add) onAdd();
        else if (this == Replace) onReplace();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
