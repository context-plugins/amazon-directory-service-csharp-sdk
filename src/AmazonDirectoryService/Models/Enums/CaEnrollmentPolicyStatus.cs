using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The current status of the CA enrollment policy. This indicates if automatic certificate enrollment is currently active, inactive, or in a transitional state. Valid values: IN_PROGRESS - The policy is being activated T SUCCESS - The policy is active and automatic certificate enrollment is operational FAILED - The policy activation or deactivation failed DISABLING - The policy is being deactivated DISABLED - The policy is inactive and automatic certificate enrollment is not available IMPAIRED - Network connectivity is impaired.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CaEnrollmentPolicyStatus>))]
public sealed class CaEnrollmentPolicyStatus : OpenStringEnum<CaEnrollmentPolicyStatus>
{
    private CaEnrollmentPolicyStatus(string value) : base(value)
    {
    }

    public static readonly CaEnrollmentPolicyStatus InProgress = new("InProgress");

    public static readonly CaEnrollmentPolicyStatus Success = new("Success");

    public static readonly CaEnrollmentPolicyStatus Failed = new("Failed");

    public static readonly CaEnrollmentPolicyStatus Disabling = new("Disabling");

    public static readonly CaEnrollmentPolicyStatus Disabled = new("Disabled");

    public static readonly CaEnrollmentPolicyStatus Impaired = new("Impaired");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<TResult> onImpaired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ when this == Impaired => onImpaired(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onSuccess,
        Action onFailed,
        Action onDisabling,
        Action onDisabled,
        Action onImpaired,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else if (this == Impaired) onImpaired();
        else otherwise(Value);
    }
}
