using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The type of update activities to retrieve. Valid values include SelfManagedInstances and HybridAdministratorAccount.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateTypeAwsDirectoryServiceOperationsApi>))]
public sealed class UpdateTypeAwsDirectoryServiceOperationsApi : OpenStringEnum<UpdateTypeAwsDirectoryServiceOperationsApi>
{
    private UpdateTypeAwsDirectoryServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly UpdateTypeAwsDirectoryServiceOperationsApi SelfManagedInstances = new(
        "SelfManagedInstances");

    public static readonly UpdateTypeAwsDirectoryServiceOperationsApi HybridAdministratorAccount = new(
        "HybridAdministratorAccount");

    public TResult Match<TResult>(Func<TResult> onSelfManagedInstances,
        Func<TResult> onHybridAdministratorAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SelfManagedInstances => onSelfManagedInstances(),
            _ when this == HybridAdministratorAccount => onHybridAdministratorAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelfManagedInstances, Action onHybridAdministratorAccount, Action<string> otherwise)
    {
        if (this == SelfManagedInstances) onSelfManagedInstances();
        else if (this == HybridAdministratorAccount) onHybridAdministratorAccount();
        else otherwise(Value);
    }
}
