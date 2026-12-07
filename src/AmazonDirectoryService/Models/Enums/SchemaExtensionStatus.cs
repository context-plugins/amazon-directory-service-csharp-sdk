using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The current status of the schema extension.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SchemaExtensionStatus>))]
public sealed class SchemaExtensionStatus : OpenStringEnum<SchemaExtensionStatus>
{
    private SchemaExtensionStatus(string value) : base(value)
    {
    }

    public static readonly SchemaExtensionStatus Initializing = new("Initializing");

    public static readonly SchemaExtensionStatus CreatingSnapshot = new("CreatingSnapshot");

    public static readonly SchemaExtensionStatus UpdatingSchema = new("UpdatingSchema");

    public static readonly SchemaExtensionStatus Replicating = new("Replicating");

    public static readonly SchemaExtensionStatus CancelInProgress = new("CancelInProgress");

    public static readonly SchemaExtensionStatus RollbackInProgress = new("RollbackInProgress");

    public static readonly SchemaExtensionStatus Cancelled = new("Cancelled");

    public static readonly SchemaExtensionStatus Failed = new("Failed");

    public static readonly SchemaExtensionStatus Completed = new("Completed");

    public TResult Match<TResult>(Func<TResult> onInitializing,
        Func<TResult> onCreatingSnapshot,
        Func<TResult> onUpdatingSchema,
        Func<TResult> onReplicating,
        Func<TResult> onCancelInProgress,
        Func<TResult> onRollbackInProgress,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initializing => onInitializing(),
            _ when this == CreatingSnapshot => onCreatingSnapshot(),
            _ when this == UpdatingSchema => onUpdatingSchema(),
            _ when this == Replicating => onReplicating(),
            _ when this == CancelInProgress => onCancelInProgress(),
            _ when this == RollbackInProgress => onRollbackInProgress(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitializing,
        Action onCreatingSnapshot,
        Action onUpdatingSchema,
        Action onReplicating,
        Action onCancelInProgress,
        Action onRollbackInProgress,
        Action onCancelled,
        Action onFailed,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == Initializing) onInitializing();
        else if (this == CreatingSnapshot) onCreatingSnapshot();
        else if (this == UpdatingSchema) onUpdatingSchema();
        else if (this == Replicating) onReplicating();
        else if (this == CancelInProgress) onCancelInProgress();
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
