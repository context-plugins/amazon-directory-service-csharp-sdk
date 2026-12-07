using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The trust relationship type. Forest is the default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustType>))]
public sealed class TrustType : OpenStringEnum<TrustType>
{
    private TrustType(string value) : base(value)
    {
    }

    public static readonly TrustType Forest = new("Forest");

    public static readonly TrustType External = new("External");

    public TResult Match<TResult>(Func<TResult> onForest, Func<TResult> onExternal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Forest => onForest(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onForest, Action onExternal, Action<string> otherwise)
    {
        if (this == Forest) onForest();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
