// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CrissCross.SettingsStorage;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Storage;
#else
namespace CrissCross.WinUI.UI.Storage;
#endif

/// <summary>Saves each tracked object's state in a separate JSON file.</summary>
/// <param name="storeFolderPath">The folder that holds the JSON files.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="JsonFileStore"/> class.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("JsonFileStore: {FolderPath}")]
public partial class JsonFileStore(string storeFolderPath) : IStore
{
    /// <summary>What to do about a type that the store does not know.</summary>
    private const string UnknownTypeMessage = "Call AllowType with a JsonTypeInfo for the type.";

    /// <summary>Configures settings serialization, including writing IP addresses as strings.</summary>
    private static readonly JsonSerializerOptions SerializerOptions = WithValueConverters(new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        Converters = { new IPAddressJsonConverter(), },
    });

    /// <summary>Describes the simple values, with the same settings as <see cref="SerializerOptions"/>.</summary>
    private static readonly SimpleValueJsonContext SimpleValues = new(new(SerializerOptions));

    /// <summary>Reads a value of an allowed type, with its type information when it has one.</summary>
    /// <param name="element">The saved value.</param>
    /// <param name="type">The allowed type.</param>
    /// <param name="typeInfo">The type information given for the type, or null.</param>
    /// <returns>The value.</returns>
    internal static object? Deserialize(JsonElement element, Type type, JsonTypeInfo? typeInfo)
    {
        if (typeInfo is not null)
        {
            return JsonSerializer.Deserialize(element.GetRawText(), typeInfo);
        }

        // An enum is saved as its number. Enum.ToObject needs no reflection over the members.
        if ((Nullable.GetUnderlyingType(type) ?? type) is { IsEnum: true } enumType && element.ValueKind == JsonValueKind.Number)
        {
            return Enum.ToObject(enumType, element.TryGetInt64(out var number) ? number : unchecked((long)element.GetUInt64()));
        }

        return SimpleValues.GetTypeInfo(type) is { } simple
            ? JsonSerializer.Deserialize(element.GetRawText(), simple)
            : SettingsFile.DeserializeUnknown(element);
    }

    /// <summary>Writes a value, with its type information when it has one.</summary>
    /// <param name="writer">The writer.</param>
    /// <param name="value">The value.</param>
    /// <param name="type">The type to write it as.</param>
    /// <param name="typeInfo">The type information given for the type, or null.</param>
    /// <exception cref="NotSupportedException">The application was trimmed and the type has no type information.</exception>
    internal static void Serialize(Utf8JsonWriter writer, object value, Type type, JsonTypeInfo? typeInfo)
    {
        if (typeInfo is not null)
        {
            JsonSerializer.Serialize(writer, value, typeInfo);
        }
        else if (SimpleValues.GetTypeInfo(type) is { } simple)
        {
            JsonSerializer.Serialize(writer, value, simple);
        }
        else if (type.IsEnum)
        {
            writer.WriteNumberValue(Convert.ToDecimal(value, CultureInfo.InvariantCulture));
        }
        else
        {
            throw new NotSupportedException($"{type} cannot be saved. {UnknownTypeMessage}");
        }
    }

    /// <summary>Adds the converters of the WinUI values to the settings of the serializer.</summary>
    /// <param name="options">The settings.</param>
    /// <returns>The same settings.</returns>
    private static JsonSerializerOptions WithValueConverters(JsonSerializerOptions options)
    {
        WinUiValueConverters.AddTo(options.Converters);
        return options;
    }

    /// <summary>Builds the folder of the running application's settings.</summary>
    /// <param name="baseFolder">The system folder that holds application data.</param>
    /// <returns>The folder path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string ConstructPath(Environment.SpecialFolder baseFolder) =>
        CrissCross.ControlRules.ApplicationFolder.ForCurrentApplication(Environment.GetFolderPath(baseFolder));

    /// <summary>Writes a value, with its type information when one was given.</summary>
    /// <param name="writer">The writer.</param>
    /// <param name="value">The value.</param>
    /// <param name="type">The type to write it as.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void WriteValue(Utf8JsonWriter writer, object value, Type type) =>
        Serialize(writer, value, type, _typeInfos.GetValueOrDefault(type));

    /// <summary>Deserializes a JSON entry value.</summary>
    /// <param name="valueProp">The value property.</param>
    /// <param name="valueType">The configured value type.</param>
    /// <returns>The deserialized value.</returns>
    private object? DeserializeEntryValue(JsonElement valueProp, Type? valueType)
    {
        try
        {
            return valueType is null
                ? SettingsFile.DeserializeUnknown(valueProp)
                : Deserialize(valueProp, valueType, _typeInfos.GetValueOrDefault(valueType));
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            return null;
        }
    }
}
