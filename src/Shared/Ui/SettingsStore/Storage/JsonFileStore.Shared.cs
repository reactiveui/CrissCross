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

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Globalization;

namespace CrissCross.Reactive.WinUI.UI.Storage;
#elif CRISSCROSS_WINUI
using System.Globalization;

namespace CrissCross.WinUI.UI.Storage;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Storage;
#else
namespace CrissCross.WPF.UI.Storage;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class JsonFileStore
{
    /// <summary>The types a settings file may name.</summary>
    private readonly KnownTypes _knownTypes = new();

    /// <summary>The type information given for the application's own types.</summary>
    private readonly ConcurrentDictionary<Type, JsonTypeInfo> _typeInfos = new();

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class.</summary>
    /// <remarks>
    /// Stores files in the current user's application data folder, under the company and title from the entry assembly when available.
    /// </remarks>
    public JsonFileStore()
        : this(true) { }

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class.</summary>
    /// <param name="perUser">Use the current user's application data folder if true, or the shared application data folder if false.</param>
    /// <remarks>
    /// Uses the company and title from the entry assembly as subfolders when available.
    /// </remarks>
    public JsonFileStore(bool perUser)
        : this(
            ConstructPath(
                perUser
                    ? Environment.SpecialFolder.ApplicationData
                    : Environment.SpecialFolder.CommonApplicationData)) { }

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class.</summary>
    /// <param name="folder">The system folder under which to store files, using the entry assembly's company and title as subfolders when available.</param>
    public JsonFileStore(Environment.SpecialFolder folder)
        : this(ConstructPath(folder)) { }

    /// <summary>Gets or sets the folder in which the store files will be located.</summary>
    public string FolderPath { get; set; } = storeFolderPath;

    /// <summary>Gets or sets the limits of this store, or null to use <see cref="ControlResourceLimits.Default"/>.</summary>
    public ControlResourceLimits? ResourceLimits { get; set; }

    /// <summary>Gets the most bytes of one settings file.</summary>
    private long MaximumFileBytes => (ResourceLimits ?? ControlResourceLimits.Default).MaximumSettingsFileBytes;

    /// <summary>Allows saved values to be read back as a type.</summary>
    /// <param name="type">The type. A nullable type also allows its value type.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is null.</exception>
    /// <remarks>
    /// Simple values, the types of tracked properties and the types this store has saved are already allowed. A file that
    /// names any other type gives plain JSON values for that entry instead.
    /// </remarks>
    public void AllowType(Type type)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);

        _knownTypes.Add(type);
    }

    /// <summary>Allows a saved value to name a type, and reads and writes its values with the given type information.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="typeInfo">The type information, usually from a <see cref="JsonSerializerContext"/>.</param>
    /// <remarks>Use this for your own types where reflection-based serialization is not available.</remarks>
    public void AllowType<T>(JsonTypeInfo<T> typeInfo)
    {
        ArgumentExceptionHelper.ThrowIfNull(typeInfo);

        UseTypeInfo(typeInfo);
    }

    /// <summary>Loads the saved values from the tracked object's JSON file.</summary>
    /// <param name="id">The tracked object's ID, used as the file name without the .json extension.</param>
    /// <returns>A case-insensitive dictionary of values by name, or an empty dictionary if no file exists.</returns>
    /// <exception cref="ArgumentException"><paramref name="id"/> leads outside <see cref="FolderPath"/>.</exception>
    /// <remarks>If reading or parsing fails, the store logs the error to debug output and returns any values it has already read.</remarks>
    public IDictionary<string, object?> GetData(string id)
    {
        var filePath = GetfilePath(id);
        Dictionary<string, object?> result = new(comparer: StringComparer.OrdinalIgnoreCase);

        if (!File.Exists(filePath))
        {
            return result;
        }

        try
        {
            using var fs = File.OpenRead(filePath);
            if (fs.Length > MaximumFileBytes)
            {
                Debug.WriteLine($"The settings file {filePath} is larger than MaximumSettingsFileBytes and was not read.");
                return result;
            }

            SettingsFile.ReadEntries(fs, result, ReadEntryValue);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }

        return result;
    }

    /// <summary>Lists the IDs of tracked objects with a JSON file in the store folder.</summary>
    /// <returns>The file names without the .json extension.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<string> ListIds() => SettingsFile.ListIds(FolderPath);

    /// <summary>Deletes the JSON file for a tracked object.</summary>
    /// <param name="id">The tracked object's ID, used as the file name without the .json extension.</param>
    /// <exception cref="ArgumentException"><paramref name="id"/> leads outside <see cref="FolderPath"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearData(string id) => SettingsFile.Delete(GetfilePath(id));

    /// <summary>Deletes all JSON files in the store folder.</summary>
    public void ClearAll()
    {
        foreach (var id in ListIds())
        {
            ClearData(id);
        }
    }

    /// <summary>Writes the named values and their runtime types to a JSON file, replacing the previous file.</summary>
    /// <param name="id">The tracked object's ID, used as the file name without the .json extension.</param>
    /// <param name="values">The values to save, keyed by name.</param>
    /// <exception cref="ArgumentNullException"><paramref name="id"/> or <paramref name="values"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="id"/> leads outside <see cref="FolderPath"/>.</exception>
    /// <exception cref="IOException">The file would be larger than <see cref="ControlResourceLimits.MaximumSettingsFileBytes"/>.</exception>
    public void SetData(string id, IDictionary<string, object?> values)
    {
        ArgumentExceptionHelper.ThrowIfNull(id);

        ArgumentExceptionHelper.ThrowIfNull(values);

        var filePath = GetfilePath(id);
        var directory = Path.GetDirectoryName(filePath);
        if (!Directory.Exists(directory))
        {
            _ = Directory.CreateDirectory(directory!);
        }

        File.WriteAllBytes(filePath, SettingsFile.WriteEntries(id, values, MaximumFileBytes, _knownTypes.Add, WriteValue));
    }

    /// <summary>Gets the full path of the settings file of an identifier, which must be inside the store folder.</summary>
    /// <param name="folderPath">The store folder, or an empty string for the current folder.</param>
    /// <param name="id">The identifier. It may name a subfolder of the store folder.</param>
    /// <returns>The full path of the file.</returns>
    /// <exception cref="ArgumentException">The identifier leads outside the store folder.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ResolveFilePath(string folderPath, string id) => SettingsFile.ResolveFilePath(folderPath, id);

    /// <summary>Allows the type of some type information, and reads and writes its values with it.</summary>
    /// <param name="typeInfo">The type information.</param>
    internal void UseTypeInfo(JsonTypeInfo typeInfo)
    {
        _knownTypes.Add(typeInfo.Type);
        _typeInfos[Nullable.GetUnderlyingType(typeInfo.Type) ?? typeInfo.Type] = typeInfo;
    }

    /// <summary>Reads one saved value as the type saved with it, when the file may name that type.</summary>
    /// <param name="value">The saved value.</param>
    /// <param name="typeName">The type name saved with it, or null.</param>
    /// <returns>The value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private object? ReadEntryValue(JsonElement value, string? typeName) =>
        DeserializeEntryValue(value, string.IsNullOrWhiteSpace(typeName) ? null : _knownTypes.Find(typeName!));

    /// <summary>Builds the path to the JSON file for a tracked object.</summary>
    /// <param name="id">The tracked object's ID.</param>
    /// <returns>The file path in the store folder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string GetfilePath(string id) => ResolveFilePath(FolderPath, id);
}
