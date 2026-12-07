using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The state of the certificate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Registering = new("Registering");

    public static readonly State Registered = new("Registered");

    public static readonly State RegisterFailed = new("RegisterFailed");

    public static readonly State Deregistering = new("Deregistering");

    public static readonly State Deregistered = new("Deregistered");

    public static readonly State DeregisterFailed = new("DeregisterFailed");

    public TResult Match<TResult>(Func<TResult> onRegistering,
        Func<TResult> onRegistered,
        Func<TResult> onRegisterFailed,
        Func<TResult> onDeregistering,
        Func<TResult> onDeregistered,
        Func<TResult> onDeregisterFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Registering => onRegistering(),
            _ when this == Registered => onRegistered(),
            _ when this == RegisterFailed => onRegisterFailed(),
            _ when this == Deregistering => onDeregistering(),
            _ when this == Deregistered => onDeregistered(),
            _ when this == DeregisterFailed => onDeregisterFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistering,
        Action onRegistered,
        Action onRegisterFailed,
        Action onDeregistering,
        Action onDeregistered,
        Action onDeregisterFailed,
        Action<string> otherwise)
    {
        if (this == Registering) onRegistering();
        else if (this == Registered) onRegistered();
        else if (this == RegisterFailed) onRegisterFailed();
        else if (this == Deregistering) onDeregistering();
        else if (this == Deregistered) onDeregistered();
        else if (this == DeregisterFailed) onDeregisterFailed();
        else otherwise(Value);
    }
}
