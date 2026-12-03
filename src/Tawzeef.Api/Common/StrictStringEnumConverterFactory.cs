using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tawzeef.Api.Common;

/// <summary>Confirmed 2026-12-03: the plain <see cref="JsonStringEnumConverter"/> accepted integers
/// (and comma-combined names), so a request could store e.g. Gender = 7 or CareerLevel = 99 — values
/// no screen can display and JobMatchCalculator silently treats as "higher than any real level".
/// Enums are now read by name only, and a name that isn't a defined member is rejected (400 via
/// model validation) for every non-[Flags] enum. Writing is unchanged (names).</summary>
public sealed class StrictStringEnumConverterFactory : JsonConverterFactory
{
    private readonly JsonStringEnumConverter _inner = new(namingPolicy: null, allowIntegerValues: false);

    public override bool CanConvert(Type typeToConvert) => _inner.CanConvert(typeToConvert);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var inner = _inner.CreateConverter(typeToConvert, options)!;
        return (JsonConverter)Activator.CreateInstance(typeof(StrictEnumConverter<>).MakeGenericType(typeToConvert), inner)!;
    }

    private sealed class StrictEnumConverter<T>(JsonConverter inner) : JsonConverter<T> where T : struct, Enum
    {
        private static readonly bool IsFlags = typeof(T).IsDefined(typeof(FlagsAttribute), inherit: false);
        private readonly JsonConverter<T> _inner = (JsonConverter<T>)inner;

        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // "Male, Female" parses to a combined value that can happen to be a defined member —
            // only flags enums may combine names.
            if (!IsFlags && reader.TokenType == JsonTokenType.String && reader.GetString()?.Contains(',') == true)
                throw new JsonException($"Only one {typeof(T).Name} value is allowed.");
            return EnsureDefined(_inner.Read(ref reader, typeToConvert, options));
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            _inner.Write(writer, value, options);

        public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            EnsureDefined(_inner.ReadAsPropertyName(ref reader, typeToConvert, options));

        public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            _inner.WriteAsPropertyName(writer, value, options);

        private static T EnsureDefined(T value) =>
            IsFlags || Enum.IsDefined(value)
                ? value
                : throw new JsonException($"'{value}' is not a valid {typeof(T).Name}.");
    }
}
