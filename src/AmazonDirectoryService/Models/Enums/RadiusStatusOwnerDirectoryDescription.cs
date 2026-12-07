using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The status of the RADIUS server.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RadiusStatusOwnerDirectoryDescription>))]
public sealed class RadiusStatusOwnerDirectoryDescription : OpenStringEnum<RadiusStatusOwnerDirectoryDescription>
{
    private RadiusStatusOwnerDirectoryDescription(string value) : base(value)
    {
    }

    public static readonly RadiusStatusOwnerDirectoryDescription Creating = new("Creating");

    public static readonly RadiusStatusOwnerDirectoryDescription Completed = new("Completed");

    public static readonly RadiusStatusOwnerDirectoryDescription Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
