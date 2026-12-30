// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using CrissCross.SettingsStorage;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="SettingsFile"/>.</summary>
public sealed class SettingsFilePropertyTests
{
    /// <summary>Checks a plain identifier resolves to a file of that name in the store folder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolveFilePath_KeepsPlainNamesInTheFolder() =>
        await Assert.That(static () => Gen.String[Gen.Char["abcXYZ019_-"], 1, 12].Sample(static id =>
        {
            var folder = Path.Combine(Path.GetTempPath(), "store");
            var file = SettingsFile.ResolveFilePath(folder, id);
            return file == Path.GetFullPath(Path.Combine(folder, $"{id}.json"));
        })).ThrowsNothing();

    /// <summary>Checks the entries written to a file are read back by name, with their type names.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WriteEntries_IsReadBackByReadEntries() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Int, Drawn.Of).Sample(static (name, number) =>
        {
            Dictionary<string, object?> saved = [with(StringComparer.Ordinal)];
            saved[name] = number;
            saved["none"] = null;
            saved["address"] = IPAddress.Loopback;
            List<Type> remembered = [];
            var bytes = SettingsFile.WriteEntries("id", saved, int.MaxValue, remembered.Add, static (writer, value, _) => writer.WriteStringValue(value.ToString()));
            Dictionary<string, object?> read = [with(StringComparer.Ordinal)];
            using var stream = new MemoryStream(bytes);
            SettingsFile.ReadEntries(stream, read, static (value, type) => $"{type?.Split(',')[0]}:{value.GetString()}");
            return read.Count == saved.Count
                && (string?)read[name] == $"System.Int32:{number}"
                && (string?)read["address"] == $"System.Net.IPAddress:{IPAddress.Loopback}"
                && remembered.Contains(typeof(IPAddress));
        })).ThrowsNothing();

    /// <summary>Checks anything that is not a named entry of an array is left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadEntries_LeavesOutWhatIsNotANamedEntry() =>
        await Assert.That(static () => Gen.OneOf("{}", "[1]", "[{}]", "[{\"Name\":\"\"}]", "[{\"Name\":2}]").Sample(static json =>
        {
            Dictionary<string, object?> read = [with(StringComparer.Ordinal)];
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
            SettingsFile.ReadEntries(stream, read, static (_, _) => null);
            return read.Count == 0;
        })).ThrowsNothing();

    /// <summary>Checks an entry with no value reads as nothing, and a file over the limit is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Entries_WithoutAValueOrOverTheLimit_AreHandled()
    {
        Dictionary<string, object?> read = [with(StringComparer.Ordinal)];
        await using var stream = new MemoryStream("[{\"Name\":\"a\"}]"u8.ToArray());
        SettingsFile.ReadEntries(stream, read, static (_, _) => "unused");

        await Assert.That(read["a"]).IsNull();
        await Assert.That(static () => SettingsFile.WriteEntries("id", new Dictionary<string, object?>(StringComparer.Ordinal), 0, static _ => { }, static (_, _, _) => { }))
            .Throws<IOException>();
    }

    /// <summary>Checks whole numbers and text survive a round trip through JSON.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeserializeUnknown_RoundTripsWhatIsSerialised() =>
        await Assert.That(static () => Gen.Select(Gen.Long, Gen.String, Drawn.Of).Sample(static (number, text) =>
        {
            using var document = JsonSerializer.SerializeToDocument(new object[] { number, text });
            var values = (List<object?>)SettingsFile.DeserializeUnknown(document.RootElement)!;
            return values[0] is long read && read == number && values[1] is string word && word == text;
        })).ThrowsNothing();
}
