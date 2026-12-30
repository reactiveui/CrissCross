// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the types a <see cref="JsonFileStore"/> accepts and the size of its files.</summary>
public sealed partial class JsonFileStorePropertyTests
{
    /// <summary>The number of generated cases, each of which writes files.</summary>
    private const int Cases = 50;

    /// <summary>The identifier of the saved values.</summary>
    private const string Id = "window";

    /// <summary>The name of the saved value.</summary>
    private const string Name = "Layout";

    /// <summary>The longest generated text.</summary>
    private const int LongestText = 2000;

    /// <summary>The most parts of a generated identifier.</summary>
    private const int LongestId = 4;

    /// <summary>The step up to the parent folder.</summary>
    private const string Parent = "..";

    /// <summary>Generates the parts of an identifier: names, the current folder and the parent folder.</summary>
    private static readonly Gen<string> Segments = Gen.OneOf(Gen.Const("a"), Gen.Const("b"), Gen.Const("window"), Gen.Const("."), Gen.Const(Parent));

    /// <summary>Generates layouts.</summary>
    private static readonly Gen<SubjectLayout> Layouts = Gen.Select(
        Gen.Int,
        Gen.Char[' ', '~'].Array[0, 20],
        static (width, title) => new SubjectLayout(width, new string(title)));

    /// <summary>An identifier works in every method while it stays in the store folder, and is refused when it leaves.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Methods_RefuseAnIdentifierThatLeavesTheFolder() =>
        await Assert.That(static () => Gen.Select(Segments.Array[1, LongestId], Gen.OneOf(Gen.Const('/'), Gen.Const('\\')), Drawn.Of).Sample(
            static (segments, separator) =>
            {
                using var folder = new TemporaryFolder();

                // Deep enough that even a store that lets an identifier out writes inside the temporary folder.
                var store = new JsonFileStore(Path.Combine(folder.Path, "a1", "a2", "a3", "a4", "store"));
                var id = string.Join(separator, segments);
                return StaysInside(segments) ? Keeps(store, id) : Refuses(store, id);
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>A rooted path and a sibling folder that starts with the same name are refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Methods_RefuseRootedPathsAndSiblingFolders()
    {
        using var folder = new TemporaryFolder();
        var path = Path.Combine(folder.Path, "store");
        var store = new JsonFileStore(path);
        var unlikely = $"crisscross-{Guid.NewGuid():N}";

        await Assert.That(Refuses(store, Path.Combine(folder.Path, "elsewhere", unlikely))).IsTrue();
        await Assert.That(Refuses(store, $"/{unlikely}")).IsTrue();
        await Assert.That(Refuses(store, $"\\{unlikely}")).IsTrue();
        await Assert.That(Refuses(store, "../store-sibling/window")).IsTrue();
        await Assert.That(Refuses(store, "..\\store-sibling\\window")).IsTrue();
        await Assert.That(Keeps(store, Path.Combine(path, "rooted-inside"))).IsTrue();
        await Assert.That(Keeps(new(path + Path.DirectorySeparatorChar), "window")).IsTrue();
    }

    /// <summary>An allowed type comes back equal; a store that was not told of it gives plain values.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AllowType_DecidesWhetherTheTypeIsReadBack() =>
        await Assert.That(static () => Gen.Select(Layouts, Gen.Bool, Drawn.Of).Sample(
            static (layout, allowed) =>
            {
                using var folder = new TemporaryFolder();
                var writer = new JsonFileStore(folder.Path);
                writer.AllowType(SubjectJsonContext.Default.SubjectLayout);
                writer.SetData(Id, new Dictionary<string, object?> { [Name] = layout });

                var reader = new JsonFileStore(folder.Path);
                if (allowed)
                {
                    reader.AllowType(SubjectJsonContext.Default.SubjectLayout);
                }

                var saved = reader.GetData(Id)[Name];
                return allowed ? layout.Equals(saved) : saved is not SubjectLayout;
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>Where reflection is not available, a type without type information is refused and nothing is written.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Serialize_WithoutTypeInformationOrReflection_IsRefused() =>
        await Assert.That(static () => Layouts.Sample(
            static layout =>
            {
                using var stream = new MemoryStream();
                using var writer = new System.Text.Json.Utf8JsonWriter(stream);
                try
                {
                    JsonFileStore.Serialize(writer, layout, typeof(SubjectLayout), null);
                    return false;
                }
                catch (NotSupportedException)
                {
                    return writer.BytesPending == 0 && stream.Length == 0;
                }
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>Settings are written and read only when their file is within the limit, and a refused save keeps the old file.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ResourceLimits_BoundTheSettingsFile() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, LongestText], Gen.Int[-3, 3], Drawn.Of).Sample(
            static (length, slack) =>
            {
                using var folder = new TemporaryFolder();
                var path = Path.Combine(folder.Path, $"{Id}.json");
                var values = new Dictionary<string, object?> { [Name] = new string('a', length) };
                new JsonFileStore(folder.Path).SetData(Id, values);
                var written = File.ReadAllText(path);
                var limited = new JsonFileStore(folder.Path) { ResourceLimits = new() { MaximumSettingsFileBytes = new FileInfo(path).Length + slack } };

                var read = limited.GetData(Id).Count;
                var refused = false;
                try
                {
                    limited.SetData(Id, values);
                }
                catch (IOException)
                {
                    refused = true;
                }

                var fits = slack >= 0;
                return read == (fits ? 1 : 0) && refused != fits && File.ReadAllText(path) == written;
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>A file over the limit and a damaged file both give no settings, and the next save replaces them.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetData_ReplacesAFileThatIsNotRead() =>
        await Assert.That(static () => Gen.Select(Layouts, Gen.Bool, Drawn.Of).Sample(
            static (layout, damaged) =>
            {
                const int Limit = 1_000;
                using var folder = new TemporaryFolder();
                var path = Path.Combine(folder.Path, $"{Id}.json");
                _ = Directory.CreateDirectory(folder.Path);
                File.WriteAllText(path, damaged ? "[{" : new string(' ', Limit + 1));
                var store = new JsonFileStore(folder.Path) { ResourceLimits = new() { MaximumSettingsFileBytes = Limit } };

                var before = store.GetData(Id).Count;
                store.SetData(Id, new Dictionary<string, object?> { [Name] = layout.Title });

                return before == 0 && layout.Title.Equals(store.GetData(Id)[Name]);
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>Follows the parts of an identifier down and up. The last part is a file name, whatever it is.</summary>
    /// <param name="segments">The parts.</param>
    /// <returns>True if no step goes above the store folder.</returns>
    private static bool StaysInside(string[] segments)
    {
        var depth = 0;
        for (var index = 0; index < segments.Length - 1 && depth >= 0; index++)
        {
            depth += segments[index] switch
            {
                Parent => -1,
                "." => 0,
                _ => 1,
            };
        }

        return depth >= 0;
    }

    /// <summary>Saves, reads and deletes the settings of an identifier.</summary>
    /// <param name="store">The store.</param>
    /// <param name="id">The identifier.</param>
    /// <returns>True if each step worked.</returns>
    private static bool Keeps(JsonFileStore store, string id)
    {
        store.SetData(id, new Dictionary<string, object?> { [Name] = id });
        var read = id.Equals(store.GetData(id)[Name]);
        store.ClearData(id);
        return read && store.GetData(id).Count == 0;
    }

    /// <summary>Tries to read, save and delete the settings of an identifier.</summary>
    /// <param name="store">The store.</param>
    /// <param name="id">The identifier.</param>
    /// <returns>True if every method refused it.</returns>
    private static bool Refuses(JsonFileStore store, string id) =>
        Throws(() => store.GetData(id))
        && Throws(() => store.SetData(id, new Dictionary<string, object?>()))
        && Throws(() => store.ClearData(id));

    /// <summary>Tells whether an action refuses its argument.</summary>
    /// <param name="action">The action.</param>
    /// <returns>True if it threw <see cref="ArgumentException"/>.</returns>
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
}
