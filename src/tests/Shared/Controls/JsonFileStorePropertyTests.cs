// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Storage;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the JSON settings store.</summary>
public sealed partial class JsonFileStorePropertyTests
{
    /// <summary>The longest generated text.</summary>
    internal const int LongestText = 16;

    /// <summary>The samples of properties that write files.</summary>
    private const int FileIterations = 50;

    /// <summary>The storage ID the tests use.</summary>
    private const string Id = "settings";

    /// <summary>The name of the saved entry.</summary>
    private const string ValueName = "value";

    /// <summary>The whole number written to the hand made file.</summary>
    private const long Whole = 3;

    /// <summary>The number of items in the hand made list.</summary>
    private const int ListLength = 2;

    /// <summary>Generates texts.</summary>
    private static readonly Gen<string> Texts = Gen.String[0, LongestText].Where(IsWellFormed);

    /// <summary>Verifies saved values come back with their types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetData_ThenGetData_RestoresTypedValues()
    {
        Gen.Select(Gen.Int, Gen.Long, Gen.Bool, Texts, Gen.UInt, Drawn.Of).Sample(
            static (number, large, flag, text, address) => InFolder(store =>
            {
                var ip = new IPAddress(address);
                Dictionary<string, object?> values = [];
                values["number"] = number;
                values["large"] = large;
                values["flag"] = flag;
                values["text"] = text;
                values["ip"] = ip;
                values["none"] = null;
                store.SetData(Id, values);
                var data = store.GetData(Id);
                return Equals(data["number"], number)
                    && Equals(data["large"], large)
                    && Equals(data["flag"], flag)
                    && Equals(data["text"], text)
                    && Equals(data["IP"], ip)
                    && data["none"] is null;
            }),
            iter: FileIterations);
        await Task.CompletedTask;
    }

    /// <summary>Verifies a file cannot choose a type: only allowed names give anything but plain JSON values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetData_NamingATypeThatIsNotAllowed_GivesPlainValues()
    {
        Type[] hostile =
        [
            typeof(FileInfo), typeof(DirectoryInfo), typeof(System.Diagnostics.ProcessStartInfo), typeof(Exception),
            typeof(List<FileInfo>), typeof(Uri[]),
        ];
        foreach (var type in hostile)
        {
            var content = $"[{{\"Type\":\"{type.AssemblyQualifiedName}\",\"Name\":\"value\",\"Value\":\"payload\"}}]";

            await Assert.That(InFolder(store =>
            {
                Write(store, content);
                return store.GetData(Id)[ValueName] is "payload";
            })).IsTrue();
        }
    }

    /// <summary>Verifies an allowed type is read back whatever version its name carries.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AllowType_LetsAFileNameThatType()
    {
        Gen.Int[0, 100].Sample(
            static version => InFolder(store =>
            {
                const string name = "System.Private.CoreLib";
                Write(
                    store,
                    $"[{{\"Type\":\"System.DayOfWeek, {name}, Version={version}.0.0.0\",\"Name\":\"value\",\"Value\":1}}]");
                var before = store.GetData(Id)[ValueName] is long;
                store.AllowType(typeof(DayOfWeek?));
                return before && store.GetData(Id)[ValueName] is DayOfWeek.Monday;
            }),
            iter: FileIterations,
            threads: 1);
        await Assert.That(static () => new JsonFileStore("folder").AllowType(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies a generic type without its arguments, which has no name a file could hold, is passed over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AllowType_WithoutAFullName_IsPassedOver()
    {
        var open = typeof(System.Collections.ObjectModel.ObservableCollection<>).BaseType!;

        await Assert.That(open.AssemblyQualifiedName).IsNull();
        await Assert.That(() => new JsonFileStore("folder").AllowType(open)).ThrowsNothing();
    }

    /// <summary>Verifies the store lists and removes the saved objects, even before its folder exists.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListIds_AndClear_FollowTheSavedFiles()
    {
        Gen.Int[1, 4].Sample(
            static count => InFolder(store =>
            {
                var empty = CountIds(store) == 0;
                store.ClearData(Id);
                store.ClearAll();
                for (var i = 0; i < count; i++)
                {
                    store.SetData($"{Id}{i}", new Dictionary<string, object?>());
                }

                var listed = CountIds(store) == count;
                store.ClearData($"{Id}0");
                var removed = CountIds(store) == count - 1;
                store.ClearAll();
                return empty && listed && removed && CountIds(store) == 0;
            }),
            iter: FileIterations);
        await Task.CompletedTask;
    }

    /// <summary>Verifies an entry without a usable type is read by the shape of its JSON.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetData_WithoutAType_ReadsTheJsonShape() =>
        await Assert.That(InFolder(static store =>
        {
            Write(
                store,
                """
                [
                  {"Name":"text","Value":"a"},
                  {"Name":"whole","Value":3},
                  {"Name":"part","Value":1.5,"Type":""},
                  {"Name":"yes","Value":true,"Type":3},
                  {"Name":"no","Value":false,"Type":"No.Such.Type, Nowhere"},
                  {"Name":"nothing","Value":null},
                  {"Name":"list","Value":[1,"b"]},
                  {"Name":"map","Value":{"key":2}},
                  {"Name":"missing"},
                  {"Name":"wrong","Value":"x","Type":"System.Int32"},
                  {"Name":"broken","Value":"y","Type":"["},
                  {"Name":""},
                  {"Name":4},
                  {"Value":5},
                  6
                ]
                """);
            var data = store.GetData(Id);
            return data.Count == 11
                && Equals(data["text"], "a")
                && Equals(data["whole"], Whole)
                && data["part"] is double
                && Equals(data["yes"], true)
                && Equals(data["no"], false)
                && data["nothing"] is null
                && data["list"] is List<object?> { Count: ListLength }
                && data["map"] is Dictionary<string, object?> { Count: 1 }
                && data["missing"] is null
                && data["wrong"] is null
                && Equals(data["broken"], "y");
        })).IsTrue();

    /// <summary>Verifies damaged or unexpected files are read as far as possible without throwing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetData_AnyContent_DoesNotThrow()
    {
        Gen.OneOf(
            Texts,
            Gen.Const("{}"),
            Gen.Const("""[{"Name":"\uD800","Value":1}]"""),
            Gen.Const("""[{"Name":"a","Value":1,"Type":"\uD800"}]"""),
            Gen.Const("""[{"Name":"a","Value":1},"""))
            .Sample(
                static content => InFolder(store =>
                {
                    Write(store, content);
                    return store.GetData(Id).Count <= 1;
                }),
                iter: FileIterations);
        await Task.CompletedTask;
    }

    /// <summary>Verifies the store folder can be replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FolderPath_KeepsTheValue()
    {
        Texts.Sample(static path =>
        {
            var store = new JsonFileStore("first");
            var first = store.FolderPath == "first";
            store.FolderPath = path;
            return first && store.FolderPath == path;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies missing arguments are rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetData_MissingArguments_Throws()
    {
        var store = new JsonFileStore(Path.GetTempPath());

        await Assert.That(() => store.SetData(null!, new Dictionary<string, object?>())).Throws<ArgumentNullException>();
        await Assert.That(() => store.SetData(Id, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies the constructors that take a system folder place the store under it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_UsesTheSystemFolder()
    {
        Gen.Bool.Sample(static perUser =>
        {
            var folder = perUser ? Environment.SpecialFolder.ApplicationData : Environment.SpecialFolder.CommonApplicationData;
            var root = Environment.GetFolderPath(folder);
            return new JsonFileStore(perUser).FolderPath.StartsWith(root, StringComparison.Ordinal)
                && new JsonFileStore(folder).FolderPath.StartsWith(root, StringComparison.Ordinal);
        });
        await Task.CompletedTask;
    }

    /// <summary>Checks a text holds no unpaired surrogate, which JSON cannot store.</summary>
    /// <param name="text">The text.</param>
    /// <returns>True when every surrogate is paired.</returns>
    private static bool IsWellFormed(string text)
    {
        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                i++;
            }
            else if (char.IsSurrogate(text[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Counts the saved objects.</summary>
    /// <param name="store">The store.</param>
    /// <returns>The count.</returns>
    private static int CountIds(JsonFileStore store)
    {
        var count = 0;
        foreach (var id in store.ListIds())
        {
            count += id.Length > 0 ? 1 : 0;
        }

        return count;
    }

    /// <summary>Writes the raw content of the settings file.</summary>
    /// <param name="store">The store.</param>
    /// <param name="content">The content.</param>
    private static void Write(JsonFileStore store, string content)
    {
        _ = Directory.CreateDirectory(store.FolderPath);
        File.WriteAllText(Path.Combine(store.FolderPath, $"{Id}.json"), content);
    }

    /// <summary>Runs work against a store in a new folder, which is removed afterwards.</summary>
    /// <param name="work">The work.</param>
    /// <returns>The result of the work.</returns>
    private static bool InFolder(Func<JsonFileStore, bool> work)
    {
        var folder = Path.Combine(Path.GetTempPath(), $"crisscross-{Guid.NewGuid():N}");
        try
        {
            return work(new(folder));
        }
        finally
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }
    }
}
