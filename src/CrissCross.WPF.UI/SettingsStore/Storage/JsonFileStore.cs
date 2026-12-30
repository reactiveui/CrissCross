// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CrissCross.SettingsStorage;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Storage;
#else
namespace CrissCross.WPF.UI.Storage;
#endif

/// <summary>Saves each tracked object's state in a separate JSON file.</summary>
/// <param name="storeFolderPath">The folder that holds the JSON files.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="JsonFileStore"/> class.
/// </remarks>
[DebuggerDisplay("{ToString(),nq}")]
public partial class JsonFileStore(string storeFolderPath) : IStore
{
    /// <summary>Configures settings serialization, including writing IP addresses as strings.</summary>
    private static readonly JsonSerializerOptions SerializerOptions = WithValueConverters(new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        Converters = { new IPAddressJsonConverter(), },
    });

    /// <summary>Adds the converters of the framework values to the store's options.</summary>
    /// <param name="options">The options.</param>
    /// <returns>The same options.</returns>
    private static JsonSerializerOptions WithValueConverters(JsonSerializerOptions options)
    {
        WpfValueConverters.AddTo(options.Converters);
        return options;
    }

    /// <summary>Builds the store path using the application's company and title when available.</summary>
    /// <param name="baseFolder">The system folder in which to place the store.</param>
    /// <returns>The combined folder path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string ConstructPath(Environment.SpecialFolder baseFolder) =>
        CrissCross.ControlRules.ApplicationFolder.ForCurrentApplication(Environment.GetFolderPath(baseFolder));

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
                : Deserialize(valueProp.GetRawText(), valueType);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            return null;
        }
    }

    /// <summary>Reads a value of an allowed type, with its type information when one was given.</summary>
    /// <param name="json">The saved value.</param>
    /// <param name="type">The allowed type.</param>
    /// <returns>The value.</returns>
    private object? Deserialize(string json, Type type) =>
        _typeInfos.TryGetValue(type, out var typeInfo)
            ? JsonSerializer.Deserialize(json, typeInfo)
            : JsonSerializer.Deserialize(json, type, SerializerOptions);

    /// <summary>Writes a value, with its type information when one was given.</summary>
    /// <param name="writer">The writer.</param>
    /// <param name="value">The value.</param>
    /// <param name="type">The type to write it as.</param>
    private void WriteValue(Utf8JsonWriter writer, object value, Type type)
    {
        if (_typeInfos.TryGetValue(type, out var typeInfo))
        {
            JsonSerializer.Serialize(writer, value, typeInfo);
            return;
        }

        JsonSerializer.Serialize(writer, value, type, SerializerOptions);
    }
}
