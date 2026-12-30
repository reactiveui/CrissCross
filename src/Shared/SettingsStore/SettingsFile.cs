// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.Json;
using CrissCross.ControlRules;

namespace CrissCross.SettingsStorage;

/// <summary>Holds the file and value rules of the JSON settings stores.</summary>
internal static class SettingsFile
{
    /// <summary>Builds the path of a settings file, refusing identifiers that lead outside the folder.</summary>
    /// <param name="folderPath">The store folder. An empty value means the working folder.</param>
    /// <param name="id">The settings identifier.</param>
    /// <returns>The full file path.</returns>
    /// <exception cref="ArgumentException">The identifier leads outside the store folder.</exception>
    internal static string ResolveFilePath(string folderPath, string id)
    {
        ArgumentExceptionHelper.ThrowIfNull(id);

        var folder = Path.GetFullPath(folderPath.Length == 0 ? "." : folderPath);
        if (folder[^1] != Path.DirectorySeparatorChar && folder[^1] != Path.AltDirectorySeparatorChar)
        {
            folder += Path.DirectorySeparatorChar;
        }

        var file = Path.GetFullPath(Path.Combine(folder, $"{id}.json"));
        return file.StartsWith(folder, StringComparison.Ordinal)
            ? file
            : throw new ArgumentException($"The identifier {id} leads outside the store folder.", nameof(id));
    }

    /// <summary>Lists the identifiers that have a settings file in a folder.</summary>
    /// <param name="folderPath">The store folder.</param>
    /// <returns>The identifiers. A missing folder has none.</returns>
    internal static List<string> ListIds(string folderPath)
    {
        List<string> identifiers = [];
        if (!Directory.Exists(folderPath))
        {
            return identifiers;
        }

        foreach (var filePath in Directory.GetFiles(folderPath, "*.json"))
        {
            identifiers.Add(Path.GetFileNameWithoutExtension(filePath));
        }

        return identifiers;
    }

    /// <summary>Deletes a file when it exists.</summary>
    /// <param name="filePath">The file path.</param>
    internal static void Delete(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return;
        }

        File.Delete(filePath);
    }

    /// <summary>Reads the named entries of a settings file into a dictionary.</summary>
    /// <param name="file">The JSON text of the file.</param>
    /// <param name="result">Receives each entry as it is read, so a later error keeps the earlier entries.</param>
    /// <param name="readValue">Reads a value, given the type name saved with it or null.</param>
    /// <remarks>A file that does not hold an array, and an entry without a name, give nothing.</remarks>
    internal static void ReadEntries(Stream file, IDictionary<string, object?> result, Func<JsonElement, string?, object?> readValue)
    {
        using var document = JsonDocument.Parse(file);
        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            return;
        }

        foreach (var element in document.RootElement.EnumerateArray())
        {
            if (element.ValueKind != JsonValueKind.Object || ReadTextProperty(element, "Name") is not { Length: > 0 } name)
            {
                continue;
            }

            result[name] = element.TryGetProperty("Value", out var value) ? readValue(value, ReadTextProperty(element, nameof(Type))) : null;
        }
    }

    /// <summary>Writes the entries of a settings file.</summary>
    /// <param name="id">The settings identifier, named in the error.</param>
    /// <param name="values">The values by name.</param>
    /// <param name="maximumBytes">The most bytes the file can have.</param>
    /// <param name="remember">Called with the type of each value, so that it can be read back.</param>
    /// <param name="writeValue">Writes a value that is not null.</param>
    /// <returns>The bytes of the file.</returns>
    /// <exception cref="IOException">The file would be larger than <paramref name="maximumBytes"/>.</exception>
    internal static byte[] WriteEntries(
        string id,
        IDictionary<string, object?> values,
        long maximumBytes,
        Action<Type> remember,
        Action<Utf8JsonWriter, object, Type> writeValue)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
        {
            writer.WriteStartArray();
            foreach (var entry in values)
            {
                writer.WriteStartObject();

                // Addresses such as IPAddress.Loopback have a private type of their own, which is saved as IPAddress.
                var type = entry.Value is IPAddress ? typeof(IPAddress) : entry.Value?.GetType();
                if (type is not null)
                {
                    remember(type);
                }

                writer.WriteString(nameof(Type), type?.AssemblyQualifiedName ?? string.Empty);
                writer.WriteString("Name", entry.Key);
                writer.WritePropertyName("Value");
                if (entry.Value is null)
                {
                    writer.WriteNullValue();
                }
                else
                {
                    writeValue(writer, entry.Value, type!);
                }

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }

        return stream.Length > maximumBytes
            ? throw new IOException($"The settings of {id} are larger than MaximumSettingsFileBytes and were not saved.")
            : stream.ToArray();
    }

    /// <summary>Reads a string property of an object.</summary>
    /// <param name="element">An object element.</param>
    /// <param name="propertyName">The property.</param>
    /// <returns>The text, or null when the property is missing or is not text.</returns>
    internal static string? ReadTextProperty(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String ? ReadText(property) : null;

    /// <summary>Reads a JSON string, treating text that is not valid Unicode as absent.</summary>
    /// <param name="element">A string element.</param>
    /// <returns>The text, or null.</returns>
    internal static string? ReadText(JsonElement element)
    {
        try
        {
            return element.GetString();
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>Reads a value whose type is not known into plain .NET values.</summary>
    /// <param name="element">The JSON value.</param>
    /// <returns>A string, a number, a boolean, a list, a dictionary or null.</returns>
    internal static object? DeserializeUnknown(JsonElement element) =>
        element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => DeserializeNumber(element),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Array => DeserializeArray(element),
            JsonValueKind.Object => DeserializeObject(element),
            _ => null,
        };

    /// <summary>Reads a number as a whole number when it is one.</summary>
    /// <param name="element">A number element.</param>
    /// <returns>A <see cref="long"/> or a <see cref="double"/>, or null when it fits neither.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static object? DeserializeNumber(JsonElement element) =>
        element.TryGetInt64(out var longValue) ? longValue : JsonNumbers.ReadDouble(element);

    /// <summary>Reads an array of unknown values.</summary>
    /// <param name="element">An array element.</param>
    /// <returns>The values.</returns>
    private static List<object?> DeserializeArray(JsonElement element)
    {
        List<object?> values = [];
        foreach (var item in element.EnumerateArray())
        {
            values.Add(DeserializeUnknown(item));
        }

        return values;
    }

    /// <summary>Reads an object of unknown values.</summary>
    /// <param name="element">An object element.</param>
    /// <returns>The values by property name.</returns>
    private static Dictionary<string, object?> DeserializeObject(JsonElement element)
    {
        Dictionary<string, object?> values = [];
        foreach (var property in element.EnumerateObject())
        {
            values[property.Name] = DeserializeUnknown(property.Value);
        }

        return values;
    }
}
