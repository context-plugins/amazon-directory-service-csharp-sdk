using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// OS version that the directory needs to be updated to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OsVersionOsUpdateSettings>))]
public sealed class OsVersionOsUpdateSettings : OpenStringEnum<OsVersionOsUpdateSettings>
{
    private OsVersionOsUpdateSettings(string value) : base(value)
    {
    }

    public static readonly OsVersionOsUpdateSettings Server2012 = new("SERVER_2012");

    public static readonly OsVersionOsUpdateSettings Server2019 = new("SERVER_2019");

    public TResult Match<TResult>(Func<TResult> onServer2012,
        Func<TResult> onServer2019,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Server2012 => onServer2012(),
            _ when this == Server2019 => onServer2019(),
            _ => otherwise(Value)
        };

    public void Match(Action onServer2012, Action onServer2019, Action<string> otherwise)
    {
        if (this == Server2012) onServer2012();
        else if (this == Server2019) onServer2019();
        else otherwise(Value);
    }
}
