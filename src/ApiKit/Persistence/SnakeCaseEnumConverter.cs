using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ApiKit.Persistence;

public sealed class SnakeCaseEnumConverter<TEnum>()
    : ValueConverter<TEnum, string>(v => ToSnakeCase(v), v => FromSnakeCase(v))
    where TEnum : struct, Enum
{
    private static readonly Dictionary<string, TEnum> Lookup =
        Enum.GetValues<TEnum>()
            .ToDictionary(ToSnakeCase, v => v, StringComparer.Ordinal);

    private static string ToSnakeCase(TEnum value)
    {
        return JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString());
    }

    private static TEnum FromSnakeCase(string value)
    {
        return Lookup.TryGetValue(value, out var result)
            ? result
            : throw new InvalidOperationException(
                $"Unknown {typeof(TEnum).Name} value '{value}' in database.");
    }
}