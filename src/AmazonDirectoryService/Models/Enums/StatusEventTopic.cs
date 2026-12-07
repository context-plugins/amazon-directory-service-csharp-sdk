using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The topic registration status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEventTopic>))]
public sealed class StatusEventTopic : OpenStringEnum<StatusEventTopic>
{
    private StatusEventTopic(string value) : base(value)
    {
    }

    public static readonly StatusEventTopic Registered = new("Registered");

    public static readonly StatusEventTopic TopicNotFound = new("Topic not found");

    public static readonly StatusEventTopic Failed = new("Failed");

    public static readonly StatusEventTopic Deleted = new("Deleted");

    public TResult Match<TResult>(Func<TResult> onRegistered,
        Func<TResult> onTopicNotFound,
        Func<TResult> onFailed,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Registered => onRegistered(),
            _ when this == TopicNotFound => onTopicNotFound(),
            _ when this == Failed => onFailed(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistered,
        Action onTopicNotFound,
        Action onFailed,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Registered) onRegistered();
        else if (this == TopicNotFound) onTopicNotFound();
        else if (this == Failed) onFailed();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
