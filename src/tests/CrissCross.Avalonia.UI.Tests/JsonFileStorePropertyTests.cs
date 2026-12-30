// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI.Storage;
#endif
using CsCheck;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks settings saved to JSON files come back as they were, and damaged files do no harm.</summary>
[System.Diagnostics.DebuggerDisplay("{_folder}")]
public sealed class JsonFileStorePropertyTests : IDisposable
{
    /// <summary>The store ID used by most tests.</summary>
    private const string Id = "window";

    /// <summary>The whole number stored after a damaged entry.</summary>
    private const long WholeNumber = 2;

    /// <summary>The fraction stored in a file.</summary>
    private const double Fraction = 1.5;

    /// <summary>The name of a saved setting.</summary>
    private const string SettingName = "value";

    /// <summary>The largest number a value is made from.</summary>
    private const int LargestNumber = 1000;

    /// <summary>How far the file length limit is tried from the file's length.</summary>
    private const int Margin = 3;

    /// <summary>The path part that names the folder above.</summary>
    private const string Parent = "..";

    /// <summary>The number of random settings files to save.</summary>
    private const int FileCount = 200;

    /// <summary>The most settings saved in one file.</summary>
    private const int MaximumSettings = 8;

    /// <summary>An ID the model saves.</summary>
    private const string FirstSaved = "first";

    /// <summary>Another ID the model saves.</summary>
    private const string SecondSaved = "second";

    /// <summary>A third ID the model saves.</summary>
    private const string ThirdSaved = "third";

    /// <summary>Makes a value of each kind an application is likely to save, with NaN and the infinities among them.</summary>
    private static readonly Gen<object?> Value = Gen.OneOf(
        Gen.Const((object?)null),
        Gen.Bool.Select(static value => (object?)value),
        Gen.Int.Select(static value => (object?)value),
        Gen.Long.Select(static value => (object?)value),
        Gen.Double.Select(static value => (object?)value),
        Gen.OneOf(double.NaN, double.PositiveInfinity, double.NegativeInfinity).Select(static value => (object?)value),
        Gen.String[Gen.Char['\0', '\ud7ff'], 0, MaximumSettings].Select(static value => (object?)value),
        Gen.Guid.Select(static value => (object?)value),
        Gen.DateTime.Select(static value => (object?)value),
        Gen.UInt.Select(static value => (object?)new IPAddress(value)),
        Gen.Enum<DayOfWeek>().Select(static value => (object?)value));

    /// <summary>The folder the test writes to.</summary>
    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"crisscross-settings-{Guid.NewGuid():N}");

    /// <inheritdoc/>
    public void Dispose()
    {
        if (!Directory.Exists(_folder))
        {
            return;
        }

        Directory.Delete(_folder, recursive: true);
    }

    /// <summary>Checks every saved value is read back with the same type and value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedValues_AreReadBackUnchanged()
    {
        var store = new JsonFileStore(_folder, StoreSettingsContext.Default);

        await Assert.That(() => Value.Array[0, MaximumSettings].Sample(
            values =>
            {
                Dictionary<string, object?> settings = [];
                for (var i = 0; i < values.Length; i++)
                {
                    settings[$"setting {i}"] = values[i];
                }

                store.SetData(Id, settings);
                var loaded = store.GetData(Id);
                foreach (var (name, value) in settings)
                {
                    if (!loaded.TryGetValue(name.ToUpperInvariant(), out var found) || !Equals(found, value))
                    {
                        return false;
                    }
                }

                return loaded.Count == settings.Count;
            },
            iter: FileCount,
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Checks a file cut short or with changed characters never throws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DamagedFile_NeverThrows()
    {
        var store = new JsonFileStore(_folder, StoreSettingsContext.Default);
        store.SetData(Id, new Dictionary<string, object?> { ["Width"] = Fraction, ["Title"] = "main", ["Day"] = DayOfWeek.Friday, ["Empty"] = null });
        var path = Path.Combine(_folder, $"{Id}.json");
        var original = await File.ReadAllBytesAsync(path);

        await Assert.That(() => Gen.Select(Gen.Int[0, original.Length], Gen.Int[0, original.Length - 1], Gen.Byte, Drawn.Of).Sample(
            (length, position, value) =>
            {
                var damaged = original.AsSpan().ToArray();
                damaged[position] = value;
                File.WriteAllBytes(path, damaged.AsSpan(0, length));
                _ = store.GetData(Id);
            },
            iter: FileCount,
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Checks one entry that cannot be read does not lose the entries around it.</summary>
    /// <param name="entry">The JSON of the entry.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("7")]
    [Arguments("""{ "Value": 1 }""")]
    [Arguments("""{ "Name": 3, "Value": 1 }""")]
    [Arguments("""{ "Name": "", "Value": 1 }""")]
    [Arguments("""{ "Name": "bad" }""")]
    [Arguments("""{ "Name": "\ud800", "Value": 1 }""")]
    [Arguments("""{ "Name": "bad", "Type": "\ud800", "Value": null }""")]
    [Arguments("""{ "Name": "bad", "Value": "\ud800" }""")]
    [Arguments("""{ "Name": "bad", "Value": { "\ud800": 1 } }""")]
    [Arguments("""{ "Name": "bad", "Type": "System.Int32", "Value": "text" }""")]
    [Arguments("""{ "Name": "bad", "Type": "System.Int32, System.Runtime, Version=abc", "Value": null }""")]
    public async Task UnreadableEntry_LeavesTheOthers(string entry)
    {
        var loaded = await LoadAsync($$"""[{ "Name": "before", "Value": 1 }, {{entry}}, { "Name": "after", "Value": 2 }]""");

        await Assert.That(loaded["before"]).IsEqualTo(1L);
        await Assert.That(loaded["after"]).IsEqualTo(WholeNumber);
        await Assert.That(loaded.TryGetValue("bad", out var bad) ? bad : null).IsNull();
    }

    /// <summary>Checks a value without a usable type is read by its JSON kind.</summary>
    /// <param name="type">The JSON of the type name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("5")]
    [Arguments("\" \"")]
    [Arguments("\"Missing.Type\"")]
    [Arguments("\"System.Type\"")]
    public async Task UnknownType_IsReadByJsonKind(string type)
    {
        var loaded = await LoadAsync($$"""[{ "Name": "mixed", "Type": {{type}}, "Value": ["text", 1.5, true, false, null, { "inner": 2 }] }]""");

        var items = await Assert.That(loaded["mixed"]).IsTypeOf<List<object?>>();
        var inner = await Assert.That(items![^1]).IsTypeOf<Dictionary<string, object?>>();
        await Assert.That(items[..^1].SequenceEqual(["text", Fraction, true, false, null])).IsTrue();
        await Assert.That(inner!["inner"]).IsEqualTo(WholeNumber);
    }

    /// <summary>
    /// Checks a settings file cannot make the store create a type the app has not named, however the file writes its name, and that a
    /// registered type is created.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnregisteredType_IsNeverCreated()
    {
        var type = typeof(Recorded);
        var assembly = type.Assembly.GetName().Name;
        await Gen.OneOf(type.AssemblyQualifiedName!, type.FullName!, $"{type.FullName}, {assembly}", $"{type.FullName}, {assembly}, Version=9.9.9.9")
            .SampleAsync(
                async name =>
                {
                    var loaded = await LoadAsync($$"""[{ "Name": "x", "Type": "{{name}}", "Value": {} }]""");
                    return loaded["x"] is Dictionary<string, object?>;
                },
                threads: 1);

        var store = new JsonFileStore(_folder, StoreSettingsContext.Default);
        store.AllowType(type);
        await WriteAsync($$"""[{ "Name": "x", "Type": "{{type.AssemblyQualifiedName}}", "Value": {} }]""");
        await Assert.That(store.GetData(Id)["x"]).IsTypeOf<Recorded>();

        // A name without its assembly still means no type.
        await WriteAsync($$"""[{ "Name": "x", "Type": "{{type.FullName}}", "Value": {} }]""");
        await Assert.That(store.GetData(Id)["x"]).IsTypeOf<Dictionary<string, object?>>();
    }

    /// <summary>
    /// Checks a new store creates no array or list, not even of plain values, until the application allows it, and that a
    /// core library name written by .NET Framework means the same type.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task ArraysAndLists_AreCreatedOnlyWhenAllowed() =>
        Gen.OneOf(Gen.Const(typeof(int[])), Gen.Const(typeof(Uri[])), Gen.Const(typeof(List<int>)), Gen.Const(typeof(List<string>)), Gen.Const(typeof(List<Recorded>)))
            .SampleAsync(
                async type =>
                {
                    var name = type.AssemblyQualifiedName!.Replace("System.Private.CoreLib", "mscorlib", StringComparison.Ordinal);
                    var store = new JsonFileStore(_folder, StoreSettingsContext.Default);
                    await WriteAsync($$"""[{ "Name": "x", "Type": "{{name}}", "Value": [] }]""");
                    var before = store.GetData(Id)["x"];
                    store.AllowType(type);
                    return before is List<object?> && store.GetData(Id)["x"]?.GetType() == type;
                },
                threads: 1);

    /// <summary>Checks allowing a nullable type allows the values of its value type, and nothing is allowed by a missing type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AllowedNullableType_AllowsItsValueType()
    {
        var store = new JsonFileStore(_folder, StoreSettingsContext.Default);
        await WriteAsync($$"""[{ "Name": "x", "Type": "{{typeof(Pair).AssemblyQualifiedName}}", "Value": {} }]""");
        await Assert.That(store.GetData(Id)["x"]).IsTypeOf<Dictionary<string, object?>>();

        store.AllowType(typeof(Pair?));

        await Assert.That(store.GetData(Id)["x"]).IsTypeOf<Pair>();
        await Assert.That(() => store.AllowType(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a file that is missing, in use or not a list gives no settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnusableFile_GivesNoSettings()
    {
        var store = new JsonFileStore(_folder);
        await Assert.That(store.GetData(Id)).IsEmpty();
        await Assert.That(await LoadAsync("{}")).IsEmpty();

        await File.WriteAllTextAsync(Path.Combine(_folder, $"{Id}.json"), """[{ "Name": "held", "Value": 1 }]""");
        await using var held = new FileStream(Path.Combine(_folder, $"{Id}.json"), FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        await Assert.That(store.GetData(Id)).IsEmpty();
    }

    /// <summary>Checks the default folder is the application's own folder below the data folder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultFolder_IsTheApplicationsOwn()
    {
        var user = ApplicationFolder.ForCurrentApplication(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
        var common = ApplicationFolder.ForCurrentApplication(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));

        await Assert.That(new JsonFileStore().FolderPath).IsEqualTo(user);
        await Assert.That(new JsonFileStore(perUser: false).FolderPath).IsEqualTo(common);
    }

    /// <summary>Checks listing and clearing against a model set of the IDs saved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedIds_FollowAModelSet()
    {
        var step = Gen.Select(Gen.Int[0, 2], Gen.OneOf(Gen.Const(FirstSaved), Gen.Const(SecondSaved), Gen.Const(ThirdSaved)), Drawn.Of);

        step.Array[0, 8].Sample(
            steps =>
            {
                JsonFileStore store = new(_folder);
                HashSet<string> model = new(store.ListIds(), StringComparer.Ordinal);
                foreach (var (kind, id) in steps)
                {
                    if (kind == 0)
                    {
                        store.SetData(id, new Dictionary<string, object?>());
                        _ = model.Add(id);
                    }
                    else if (kind == 1)
                    {
                        store.ClearData(id);
                        _ = model.Remove(id);
                    }
                    else
                    {
                        store.ClearAll();
                        model.Clear();
                    }

                    if (!model.SetEquals(store.ListIds()))
                    {
                        return false;
                    }
                }

                return store.FolderPath == _folder;
            },
            threads: 1);

        await Assert.That(new JsonFileStore(_folder).FolderPath).IsEqualTo(_folder);
    }

    /// <summary>Checks the default stores sit under the folder for one user or for all.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultStores_SitInTheirSpecialFolder()
    {
        Gen.Bool.Sample(
            static perUser =>
            {
                var folder = perUser ? Environment.SpecialFolder.ApplicationData : Environment.SpecialFolder.CommonApplicationData;
                var store = perUser ? new JsonFileStore() : new JsonFileStore(perUser);
                return store.FolderPath.StartsWith(Environment.GetFolderPath(folder), StringComparison.Ordinal);
            },
            iter: 10,
            threads: 1);

        await Assert.That(new JsonFileStore(perUser: false).FolderPath).StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
    }

    /// <summary>Checks IDs are listed, and removed one at a time or all together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearedIds_AreNoLongerListed()
    {
        var store = new JsonFileStore(_folder);
        await Assert.That(store.ListIds()).IsEmpty();
        store.SetData("first", new Dictionary<string, object?>());
        store.SetData("second", new Dictionary<string, object?>());
        store.SetData("third", new Dictionary<string, object?>());

        store.ClearData("second");
        store.ClearData("never saved");
        await Assert.That(store.ListIds()).IsEquivalentTo(["first", "third"]);

        store.ClearAll();
        await Assert.That(store.ListIds()).IsEmpty();
    }

    /// <summary>Checks the store without reflection writes and reads each value it always allows as the reflection store does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrimSafeStore_MatchesTheReflectionStoreForAlwaysAllowedValues()
    {
        var reflected = new JsonFileStore(Path.Combine(_folder, "reflected"));
        var trimSafe = new JsonFileStore(Path.Combine(_folder, "safe"), StoreSettingsContext.Default);
        var number = Gen.Int[0, LargestNumber];
        var simple = Gen.OneOf(
            Value.Where(static value => value is not DayOfWeek),
            number.Select(static value => (object?)(char)value),
            number.Select(static value => (object?)(byte)(value % byte.MaxValue)),
            number.Select(static value => (object?)(short)value),
            number.Select(static value => (object?)(uint)value),
            number.Select(static value => (object?)(float)value),
            number.Select(static value => (object?)(decimal)value),
            number.Select(static value => (object?)DateOnly.FromDayNumber(value)),
            number.Select(static value => (object?)TimeSpan.FromSeconds(value)),
            number.Select(static value => (object?)new Uri($"https://example.com/{value}")),
            number.Select(static value => (object?)new Version(value, 1)),
            number.Select(static value => (object?)new global::Avalonia.Point(value, value + 1)),
            number.Select(static value => (object?)new global::Avalonia.Size(value, double.NaN)),
            number.Select(static value => (object?)new global::Avalonia.Rect(value, value, value, value)),
            number.Select(static value => (object?)new global::Avalonia.Thickness(value)),
            number.Select(static value => (object?)new global::Avalonia.PixelPoint(value, 1)),
            number.Select(static value => (object?)new global::Avalonia.PixelSize(value, 1)),
            number.Select(static value => (object?)new global::Avalonia.Controls.GridLength(value, global::Avalonia.Controls.GridUnitType.Star)),
            Gen.Enum<global::Avalonia.Controls.WindowState>().Select(static value => (object?)value));

        await Assert.That(() => simple.Array[1, MaximumSettings].Sample(
            values =>
            {
                Dictionary<string, object?> settings = [];
                for (var i = 0; i < values.Length; i++)
                {
                    settings[$"setting {i}"] = values[i];
                }

                reflected.SetData(Id, settings);
                trimSafe.SetData(Id, settings);
                var expected = reflected.GetData(Id);
                var actual = trimSafe.GetData(Id);
                var same = File.ReadAllText(Path.Combine(reflected.FolderPath, $"{Id}.json")) == File.ReadAllText(Path.Combine(trimSafe.FolderPath, $"{Id}.json"));
                foreach (var (name, value) in expected)
                {
                    // An Avalonia size holding NaN does not equal itself, so its text is compared too.
                    same &= Equals(actual[name], value) || (value is global::Avalonia.Size && value.ToString() == actual[name]?.ToString());
                }

                return same && actual.Count == expected.Count;
            },
            iter: FileCount,
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Checks Avalonia positions, sizes and lengths come back as they were saved, with and without reflection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedAvaloniaValues_AreReadBackUnchanged()
    {
        JsonFileStore[] stores = [new(Path.Combine(_folder, "reflected")), new(Path.Combine(_folder, "safe"), StoreSettingsContext.Default)];
        var part = Gen.OneOf(Gen.Int[0, LargestNumber].Select(static value => (double)value), Gen.Double[0, LargestNumber], Gen.Const(double.PositiveInfinity));
        var whole = Gen.Int[0, LargestNumber];
        var values = Gen.Select(
            Gen.Select(part, part, part, part, Drawn.Of),
            Gen.Select(whole, whole, Drawn.Of),
            Gen.Enum<global::Avalonia.Controls.GridUnitType>(),
            static (parts, numbers, unit) => new object[]
            {
                new global::Avalonia.Point(parts.First, parts.Second),
                new global::Avalonia.Size(parts.First, parts.Second),
                new global::Avalonia.Rect(parts.First, parts.Second, parts.Third, parts.Fourth),
                new global::Avalonia.Thickness(parts.First, parts.Second, parts.Third, parts.Fourth),
                new global::Avalonia.PixelPoint(numbers.First, numbers.Second),
                new global::Avalonia.PixelSize(numbers.First, numbers.Second),
                double.IsPositiveInfinity(parts.First)
                    ? global::Avalonia.Controls.GridLength.Auto
                    : new global::Avalonia.Controls.GridLength(parts.First, unit),
            });

        await Assert.That(() => values.Sample(
            saved =>
            {
                Dictionary<string, object?> settings = [];
                for (var i = 0; i < saved.Length; i++)
                {
                    settings[$"setting {i}"] = saved[i];
                }

                var same = true;
                foreach (var store in stores)
                {
                    store.SetData(Id, settings);
                    var loaded = store.GetData(Id);
                    foreach (var (name, value) in settings)
                    {
                        same &= Equals(loaded[name], value);
                    }
                }

                return same;
            },
            iter: FileCount,
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Checks one value of each Avalonia kind comes back, which reflection serialization of a type with several constructors lost.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedAvaloniaValue_OfEachKindComesBack()
    {
        object[] values =
        [
            new global::Avalonia.Point(Fraction, WholeNumber),
            new global::Avalonia.Size(Fraction, WholeNumber),
            new global::Avalonia.Rect(Fraction, WholeNumber, Fraction, WholeNumber),
            new global::Avalonia.Thickness(Fraction, WholeNumber, Fraction, WholeNumber),
            new global::Avalonia.PixelPoint(FileCount, Margin),
            new global::Avalonia.PixelSize(FileCount, Margin),
            new global::Avalonia.Controls.GridLength(Fraction, global::Avalonia.Controls.GridUnitType.Star),
            new global::Avalonia.CornerRadius(Fraction, WholeNumber, Fraction, WholeNumber),
            global::Avalonia.Media.Colors.SteelBlue,
        ];
        var store = new JsonFileStore(_folder);

        using (Assert.Multiple())
        {
            foreach (var value in values)
            {
                store.SetData(Id, new Dictionary<string, object?> { [SettingName] = value });

                await Assert.That(store.GetData(Id)[SettingName]).IsEqualTo(value);
            }
        }
    }

    /// <summary>Checks types can be allowed on several threads while settings that name them are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AllowType_WorksWhileSettingsAreRead()
    {
        const int Readers = 3;
        const int Rounds = 500;
        const long Saved = 7;
        new JsonFileStore(_folder, StoreSettingsContext.Default)
            .SetData(Id, new Dictionary<string, object?> { [SettingName] = new Pair((int)Saved) });
        Type[] others = [typeof(int[]), typeof(long[]), typeof(DayOfWeek), typeof(List<int>), typeof(DayOfWeek?), typeof(Recorded)];

        for (var round = 0; round < Readers; round++)
        {
            var store = new JsonFileStore(_folder, System.Text.Json.Serialization.Metadata.JsonTypeInfoResolver.Combine());
            var allowing = Task.Run(() =>
            {
                for (var i = 0; i < Rounds; i++)
                {
                    store.AllowType(others[i % others.Length]);
                    store.AllowType(StoreSettingsContext.Default.Pair);
                }
            });
            var reading = new Task<bool>[Readers];
            for (var reader = 0; reader < Readers; reader++)
            {
                reading[reader] = Task.Run(() =>
                {
                    var sound = true;
                    for (var i = 0; i < Rounds; i++)
                    {
                        // Before the type is allowed, the value is read as plain JSON.
                        sound &= store.GetData(Id)[SettingName] is Pair { First: (int)Saved } or Dictionary<string, object?>;
                    }

                    return sound;
                });
            }

            await allowing;
            await Assert.That(await Task.WhenAll(reading)).DoesNotContain(false);
            await Assert.That(store.GetData(Id)[SettingName]).IsEqualTo(new Pair((int)Saved));
        }
    }

    /// <summary>Checks a size written by an earlier version, which also held values worked out from it, is now read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedSize_WithWorkedOutValuesIsReadBack()
    {
        var loaded = await LoadAsync(SizeEntry("""{ "AspectRatio": 0.75, "Extra": { "Width": 9 }, "Width": 1.5, "Height": 2 }"""));

        await Assert.That(loaded[SettingName]).IsEqualTo(new global::Avalonia.Size(Fraction, WholeNumber));
    }

    /// <summary>Checks a size that is damaged gives no value.</summary>
    /// <param name="saved">The saved value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("5")]
    [Arguments("""{ "Width": "wide" }""")]
    [Arguments("""{ "Width": "1.5" }""")]
    [Arguments("""{ "Width": true }""")]
    public async Task DamagedSize_GivesNoValue(string saved)
    {
        var loaded = await LoadAsync(SizeEntry(saved));

        await Assert.That(loaded[SettingName]).IsNull();
    }

    /// <summary>Checks a length that no grid length can have gives no value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImpossibleGridLength_GivesNoValue()
    {
        var type = typeof(global::Avalonia.Controls.GridLength).AssemblyQualifiedName;

        var loaded = await LoadAsync($$"""[{ "Type": "{{type}}", "Name": "{{SettingName}}", "Value": { "Value": -1, "GridUnitType": 1 } }]""");

        await Assert.That(loaded[SettingName]).IsNull();
    }

    /// <summary>Checks the path of a file in a root folder or the current folder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FilePath_WorksForARootAndTheCurrentFolder()
    {
        var root = Path.GetPathRoot(_folder)!;

        await Assert.That(JsonFileStore.ResolveFilePath(root, Id)).IsEqualTo(Path.Combine(root, $"{Id}.json"));
        await Assert.That(JsonFileStore.ResolveFilePath(string.Empty, Id)).IsEqualTo(Path.GetFullPath($"{Id}.json"));
    }

    /// <summary>Checks the store without reflection saves your own types through your context or type information, and refuses others.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrimSafeStore_SavesDescribedTypesAndRefusesOthers()
    {
        var store = new JsonFileStore(_folder, StoreSettingsContext.Default);

        await Assert.That(() => Gen.Int.Sample(
            number =>
            {
                store.SetData(Id, new Dictionary<string, object?> { [SettingName] = new Pair(number), ["other"] = new Recorded { Number = number } });
                var loaded = store.GetData(Id);
                return Equals(loaded[SettingName], new Pair(number)) && loaded["other"] is Recorded other && other.Number == number;
            },
            iter: FileCount,
            threads: 1)).ThrowsNothing();

        var undescribed = new JsonFileStore(_folder, System.Text.Json.Serialization.Metadata.JsonTypeInfoResolver.Combine());
        await Assert.That(() => undescribed.SetData(Id, new Dictionary<string, object?> { [SettingName] = new Pair(1) })).Throws<NotSupportedException>();

        // A type described on its own is saved without a resolver for it.
        undescribed.AllowType(StoreSettingsContext.Default.Pair);
        undescribed.SetData(Id, new Dictionary<string, object?> { [SettingName] = new Pair(1) });
        await Assert.That(undescribed.GetData(Id)[SettingName]).IsEqualTo(new Pair(1));
    }

    /// <summary>Checks type information is used in place of reflection by a reflection store too, and a missing argument is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AllowType_WithTypeInformationReadsTheTypeBack()
    {
        var writer = new JsonFileStore(_folder, StoreSettingsContext.Default);
        writer.SetData(Id, new Dictionary<string, object?> { [SettingName] = new Pair(1) });
        var reader = new JsonFileStore(_folder, StoreSettingsContext.Default);
        reader.AllowType(StoreSettingsContext.Default.Pair);

        await Assert.That(reader.GetData(Id)[SettingName]).IsEqualTo(new Pair(1));
        await Assert.That(() => reader.AllowType<Pair>(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => new JsonFileStore(_folder, null!)).Throws<ArgumentNullException>();
        await Assert.That(new JsonFileStore(true, StoreSettingsContext.Default).FolderPath).IsEqualTo(new JsonFileStore().FolderPath);
    }

    /// <summary>Checks a file at or below the size limit is saved and read, and a longer one is neither saved nor read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SettingsFileLimit_IsHonoured()
    {
        await Assert.That(() => Gen.Select(Gen.Int[0, MaximumSettings * Margin], Gen.Int[-Margin, Margin], Drawn.Of).Sample(
            (length, difference) =>
            {
                var path = Path.Combine(_folder, $"{Id}.json");
                var unlimited = new JsonFileStore(_folder);
                unlimited.SetData(Id, new Dictionary<string, object?> { [SettingName] = new string('a', length) });
                var size = new FileInfo(path).Length;
                var limited = new JsonFileStore(_folder) { ResourceLimits = new() { MaximumSettingsFileBytes = size + difference } };
                var read = limited.GetData(Id).Count;

                File.Delete(path);
                var refused = false;
                try
                {
                    limited.SetData(Id, new Dictionary<string, object?> { [SettingName] = new string('a', length) });
                }
                catch (IOException)
                {
                    refused = true;
                }

                var fits = difference >= 0;
                return read == (fits ? 1 : 0) && refused != fits && File.Exists(path) == fits;
            },
            iter: FileCount,
            threads: 1)).ThrowsNothing();

        await Assert.That(new JsonFileStore(_folder).ResourceLimits).IsNull();
    }

    /// <summary>Checks an identifier works in every method while it stays in the store folder, and is refused when it leaves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Methods_RefuseAnIdentifierThatLeavesTheFolder() =>
        await Assert.That(() => Gen.Select(
            Gen.OneOf(Gen.Const("a"), Gen.Const("b"), Gen.Const(Id), Gen.Const("."), Gen.Const(Parent)).Array[1, Margin * Margin],
            Gen.OneOf(Gen.Const(Path.DirectorySeparatorChar), Gen.Const(Path.AltDirectorySeparatorChar)),
            Drawn.Of).Sample(
            (segments, separator) =>
            {
                // Deep enough that even a store that lets an identifier out writes inside the temporary folder.
                var root = Path.Combine(_folder, Guid.NewGuid().ToString("N"), "1", "2", "3", "4", "5", "6", "7", "8", "9");
                var store = new JsonFileStore(Path.Combine(root, "store"));
                var id = string.Join(separator, segments);
                return StaysInside(segments) ? Keeps(store, id) : Refuses(store, id);
            },
            iter: FileCount,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a rooted path and a sibling folder that starts with the same name are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Methods_RefuseRootedPathsAndSiblingFolders()
    {
        var path = Path.Combine(_folder, "store");
        var store = new JsonFileStore(path);

        using (Assert.Multiple())
        {
            await Assert.That(Refuses(store, Path.Combine(_folder, "elsewhere", Id))).IsTrue();
            await Assert.That(Refuses(store, Path.Combine(Parent, "store-sibling", Id))).IsTrue();
            await Assert.That(Keeps(store, Path.Combine(path, "rooted-inside"))).IsTrue();
            await Assert.That(Keeps(new(path + Path.DirectorySeparatorChar), Id)).IsTrue();
        }
    }

    /// <summary>Tells whether an identifier made of these parts names a file inside the store folder.</summary>
    /// <param name="segments">The parts of the identifier.</param>
    /// <returns><see langword="true"/> when no folder part climbs above the store folder. The last part is part of the file name.</returns>
    private static bool StaysInside(string[] segments)
    {
        var depth = 0;
        for (var i = 0; i < segments.Length - 1; i++)
        {
            depth += segments[i] switch
            {
                Parent => -1,
                "." => 0,
                _ => 1,
            };

            if (depth < 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Saves, reads and deletes settings under an identifier.</summary>
    /// <param name="store">The store.</param>
    /// <param name="id">The identifier.</param>
    /// <returns><see langword="true"/> when the settings came back and were deleted.</returns>
    private static bool Keeps(JsonFileStore store, string id)
    {
        store.SetData(id, new Dictionary<string, object?> { [SettingName] = WholeNumber });
        var path = Path.Combine(store.FolderPath, $"{id}.json");
        var kept = File.Exists(path) && Equals(store.GetData(id).TryGetValue(SettingName, out var value) ? value : null, WholeNumber);
        store.ClearData(id);
        return kept && !File.Exists(path);
    }

    /// <summary>Tries to save, read and delete settings under an identifier that leaves the store folder.</summary>
    /// <param name="store">The store.</param>
    /// <param name="id">The identifier.</param>
    /// <returns><see langword="true"/> when every method refused it and a file already there is untouched.</returns>
    private static bool Refuses(JsonFileStore store, string id)
    {
        const string Untouched = "untouched";
        var path = Path.GetFullPath(Path.Combine(store.FolderPath, $"{id}.json"));
        _ = Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, Untouched);
        var refused = Throws(() => store.GetData(id))
            && Throws(() => store.SetData(id, new Dictionary<string, object?>()))
            && Throws(() => store.ClearData(id));
        return refused && File.ReadAllText(path) == Untouched;
    }

    /// <summary>Tells whether an action is refused for its argument.</summary>
    /// <param name="action">The action.</param>
    /// <returns><see langword="true"/> when it throws <see cref="ArgumentException"/>.</returns>
    private static bool Throws(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }

    /// <summary>Writes a settings file that holds one size.</summary>
    /// <param name="value">The saved value.</param>
    /// <returns>The file's text.</returns>
    private static string SizeEntry(string value) =>
        $$"""[{ "Type": "{{typeof(global::Avalonia.Size).AssemblyQualifiedName}}", "Name": "{{SettingName}}", "Value": {{value}} }]""";

    /// <summary>Loads settings from hand-written JSON.</summary>
    /// <param name="json">The file's text.</param>
    /// <returns>The settings.</returns>
    private async Task<IDictionary<string, object?>> LoadAsync(string json)
    {
        await WriteAsync(json);
        return new JsonFileStore(_folder).GetData(Id);
    }

    /// <summary>Writes the settings file by hand.</summary>
    /// <param name="json">The file's text.</param>
    /// <returns>A task representing the asynchronous write.</returns>
    private async Task WriteAsync(string json)
    {
        _ = Directory.CreateDirectory(_folder);
        await File.WriteAllTextAsync(Path.Combine(_folder, $"{Id}.json"), json);
    }

    /// <summary>A value type that a settings file might name.</summary>
    /// <param name="First">The first number.</param>
    [System.Diagnostics.DebuggerDisplay("Pair: {First}")]
    public readonly record struct Pair(int First);

    /// <summary>A type that a settings file might name.</summary>
    [System.Diagnostics.DebuggerDisplay("Recorded: {Number}")]
    public sealed class Recorded
    {
        /// <summary>Gets or sets the saved number.</summary>
        public int Number { get; set; }
    }
}
