// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CrissCross.ControlRules;
using CrissCross.SettingsStorage;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Storage;
#else
namespace CrissCross.Avalonia.UI.Storage;
#endif

/// <summary>An implementation of IStore that saves data to a JSON file. Each ID has its own file, named <c>{id}.json</c>, in <see cref="FolderPath"/>.</summary>
/// <remarks>
/// Simple values and common Avalonia types are always supported. Describe your own types with a constructor that takes an
/// <see cref="IJsonTypeInfoResolver"/>, such as your own source generated <see cref="JsonSerializerContext"/>, or with <see cref="AllowType{T}"/>.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("JsonFileStore: {FolderPath}")]
public class JsonFileStore : IStore
{
    /// <summary>The types that a file may name.</summary>
    private readonly StoredTypes _types = new();

    /// <summary>Options used to convert stored values to and from JSON.</summary>
    private readonly JsonSerializerOptions _options;

    /// <summary>The type information given for the application's own types.</summary>
    private readonly ConcurrentDictionary<Type, JsonTypeInfo> _typeInfos = new();

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class. It stores files in the per-user application data folder.</summary>
    public JsonFileStore()
        : this(true) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonFileStore"/> class.
    /// Creates a JsonFileStore that will store files in a per-user or per-machine folder.
    /// </summary>
    /// <param name="perUser">
    /// Specifies which folder stores the data. <c>true</c> uses the per-user application data folder; <c>false</c> uses the shared, per-machine one.
    /// The company and title of the entry assembly, when set, become subfolders.
    /// </param>
    public JsonFileStore(bool perUser)
        : this(GetDefaultFolder(perUser)) { }

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class.</summary>
    /// <param name="storeFolderPath">The folder inside which the json files for tracked objects will be stored.</param>
    public JsonFileStore(string storeFolderPath)
    {
        FolderPath = storeFolderPath;
        _options = CreateOptions(StoredValueContext.Default);
    }

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class that also reads and writes your own types.</summary>
    /// <param name="perUser">
    /// Specifies which folder stores the data. <c>true</c> uses the per-user application data folder; <c>false</c> uses the shared, per-machine one.
    /// The company and title of the application, when set, become subfolders.
    /// </param>
    /// <param name="typeInfoResolver">Describes your own types, such as your <see cref="JsonSerializerContext"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="typeInfoResolver"/> is <see langword="null"/>.</exception>
    public JsonFileStore(bool perUser, IJsonTypeInfoResolver typeInfoResolver)
        : this(GetDefaultFolder(perUser), typeInfoResolver) { }

    /// <summary>Initializes a new instance of the <see cref="JsonFileStore"/> class that also reads and writes your own types.</summary>
    /// <param name="storeFolderPath">The folder inside which the json files for tracked objects will be stored.</param>
    /// <param name="typeInfoResolver">Describes your own types, such as your <see cref="JsonSerializerContext"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="typeInfoResolver"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// The simple values and Avalonia sizes this store always allows need no description from you. Saving a type that neither
    /// the resolver nor <see cref="AllowType{T}"/> describes throws <see cref="NotSupportedException"/>.
    /// </remarks>
    public JsonFileStore(string storeFolderPath, IJsonTypeInfoResolver typeInfoResolver)
    {
        ArgumentExceptionHelper.ThrowIfNull(typeInfoResolver);
        FolderPath = storeFolderPath;
        _options = CreateOptions(JsonTypeInfoResolver.Combine(typeInfoResolver, StoredValueContext.Default));
    }

    /// <summary>Gets or sets the folder in which the store files will be located.</summary>
    public string FolderPath { get; set; }

    /// <summary>Gets or sets the limits of this store, or <see langword="null"/> to use <see cref="ControlResourceLimits.Default"/>.</summary>
    public ControlResourceLimits? ResourceLimits { get; set; }

    /// <summary>Gets the most bytes of one settings file.</summary>
    private long MaximumFileBytes => (ResourceLimits ?? ControlResourceLimits.Default).MaximumSettingsFileBytes;

    /// <summary>Allows a saved value to name a type, and reads and writes its values with the given type information.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="typeInfo">The type information, usually a property of your <see cref="JsonSerializerContext"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="typeInfo"/> is <see langword="null"/>.</exception>
    public void AllowType<T>(JsonTypeInfo<T> typeInfo)
    {
        ArgumentExceptionHelper.ThrowIfNull(typeInfo);

        // The metadata goes in first: a read on another thread that finds the type must also find how to read it.
        _typeInfos[Nullable.GetUnderlyingType(typeInfo.Type) ?? typeInfo.Type] = typeInfo;
        _types.Add(typeInfo.Type);
    }

    /// <summary>Allows saved values to be read back as a type.</summary>
    /// <param name="type">The type. A nullable type also allows its value type.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// Simple values, common Avalonia sizes and the types this store has saved are already allowed. A file that names any other
    /// type gives plain JSON values for that entry instead, so allow a type before reading a file that an earlier run saved.
    /// </remarks>
    public void AllowType(Type type)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);
        _types.Add(type);
    }

    /// <inheritdoc/>
    /// <exception cref="NotSupportedException">The JSON serializer does not support a saved value type.</exception>
    /// <exception cref="ArgumentException"><paramref name="id"/> leads outside <see cref="FolderPath"/>.</exception>
    /// <remarks>
    /// Names are matched without regard to letter case. A missing file gives an empty dictionary.
    /// File access errors and invalid JSON are ignored, and the result holds only the entries read before the error.
    /// A value that cannot be converted from JSON is returned as <see langword="null"/>.
    /// When the saved type is not known (see <see cref="AllowType"/>), numbers become <see cref="long"/> or <see cref="double"/>,
    /// objects become dictionaries and arrays become lists.
    /// </remarks>
    public IDictionary<string, object?> GetData(string id)
    {
        var filePath = GetFilePath(id);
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
                return result;
            }

            SettingsFile.ReadEntries(fs, result, ReadValue);
        }
        catch (Exception exception) when (IsUnreadable(exception))
        {
            // A file that cannot be read counts as having no saved data.
        }

        return result;
    }

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException"><paramref name="id"/> or <paramref name="values"/> is <see langword="null"/>.</exception>
    /// <exception cref="NotSupportedException">The JSON serializer does not support the type of a value.</exception>
    /// <exception cref="ArgumentException"><paramref name="id"/> leads outside <see cref="FolderPath"/>.</exception>
    /// <exception cref="IOException">The file would be larger than <see cref="ControlResourceLimits.MaximumSettingsFileBytes"/>.</exception>
    /// <remarks>This method creates the folder if needed and replaces any existing file. It saves each value with its type name. File errors are not caught.</remarks>
    public void SetData(string id, IDictionary<string, object?> values)
    {
        ArgumentExceptionHelper.ThrowIfNull(id);
        ArgumentExceptionHelper.ThrowIfNull(values);

        var filePath = GetFilePath(id);
        _ = Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath))!);

        File.WriteAllBytes(filePath, SettingsFile.WriteEntries(id, values, MaximumFileBytes, _types.Add, WriteValue));
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<string> ListIds() => SettingsFile.ListIds(FolderPath);

    /// <inheritdoc/>
    /// <exception cref="ArgumentException"><paramref name="id"/> leads outside <see cref="FolderPath"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearData(string id) => SettingsFile.Delete(GetFilePath(id));

    /// <inheritdoc/>
    public void ClearAll()
    {
        foreach (var id in ListIds())
        {
            ClearData(id);
        }
    }

    /// <summary>Determines whether an error means only that a saved file cannot be read.</summary>
    /// <param name="exception">The error.</param>
    /// <returns><see langword="true"/> for a file, permission or format error.</returns>
    internal static bool IsUnreadable(Exception exception) => exception is IOException or JsonException or UnauthorizedAccessException;

    /// <summary>Gets the full path of the settings file of an identifier, which must be inside the store folder.</summary>
    /// <param name="folderPath">The store folder, or an empty string for the current folder.</param>
    /// <param name="id">The identifier. It may name a subfolder of the store folder.</param>
    /// <returns>The full path of the file.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="id"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The identifier leads outside the store folder.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ResolveFilePath(string folderPath, string id) => SettingsFile.ResolveFilePath(folderPath, id);

    /// <summary>Creates the options that stored values are converted with. An automatic width or height is NaN, so NaN must be allowed.</summary>
    /// <param name="resolver">Describes the types.</param>
    /// <returns>The options.</returns>
    private static JsonSerializerOptions CreateOptions(IJsonTypeInfoResolver resolver)
    {
        JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = false,
            DefaultIgnoreCondition = JsonIgnoreCondition.Never,
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
            Converters = { new IPAddressJsonConverter() },
            TypeInfoResolver = resolver,
        };
        AvaloniaValueConverters.AddTo(options.Converters);
        return options;
    }

    /// <summary>Gets the default store folder.</summary>
    /// <param name="perUser">Whether the folder is the user's own.</param>
    /// <returns>The folder path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GetDefaultFolder(bool perUser) =>
        ApplicationFolder.ForCurrentApplication(
            Environment.GetFolderPath(perUser
                ? Environment.SpecialFolder.ApplicationData
                : Environment.SpecialFolder.CommonApplicationData));

    /// <summary>Gets how a type is read and written.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The type information given for it, or that of the options.</returns>
    /// <exception cref="NotSupportedException">Nothing describes the type.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private JsonTypeInfo GetTypeInfo(Type type) => _typeInfos.TryGetValue(type, out var typeInfo) ? typeInfo : _options.GetTypeInfo(type);

    /// <summary>Reads one stored value.</summary>
    /// <param name="value">The JSON value.</param>
    /// <param name="typeName">The type name saved with it.</param>
    /// <returns>The value, or <see langword="null"/> when it cannot be converted.</returns>
    private object? ReadValue(JsonElement value, string? typeName)
    {
        try
        {
            var type = typeName is null ? null : _types.Find(typeName);
            return type is null ? SettingsFile.DeserializeUnknown(value) : JsonSerializer.Deserialize(value.GetRawText(), GetTypeInfo(type));
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException or InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>Writes one stored value.</summary>
    /// <param name="writer">The writer.</param>
    /// <param name="value">The value.</param>
    /// <param name="type">The type it is saved as.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void WriteValue(Utf8JsonWriter writer, object value, Type type) =>JsonSerializer.Serialize(writer, value, GetTypeInfo(type));

    /// <summary>Builds the path of the file that stores an ID.</summary>
    /// <param name="id">The store ID, used as the file name without extension.</param>
    /// <returns>The full file path inside <see cref="FolderPath"/>.</returns>
    /// <exception cref="ArgumentException">The identifier leads outside <see cref="FolderPath"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string GetFilePath(string id) => ResolveFilePath(FolderPath, id);
}
