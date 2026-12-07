using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// Reason the request was unauthorized.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonIamauth>))]
public sealed class ReasonIamauth : OpenStringEnum<ReasonIamauth>
{
    private ReasonIamauth(string value) : base(value)
    {
    }

    public static readonly ReasonIamauth IamAuth = new("IAM_AUTH");

    public static readonly ReasonIamauth DirectoryAuth = new("DIRECTORY_AUTH");

    public static readonly ReasonIamauth DataDisabled = new("DATA_DISABLED");

    public TResult Match<TResult>(Func<TResult> onIamAuth,
        Func<TResult> onDirectoryAuth,
        Func<TResult> onDataDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IamAuth => onIamAuth(),
            _ when this == DirectoryAuth => onDirectoryAuth(),
            _ when this == DataDisabled => onDataDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onIamAuth, Action onDirectoryAuth, Action onDataDisabled, Action<string> otherwise)
    {
        if (this == IamAuth) onIamAuth();
        else if (this == DirectoryAuth) onDirectoryAuth();
        else if (this == DataDisabled) onDataDisabled();
        else otherwise(Value);
    }
}
