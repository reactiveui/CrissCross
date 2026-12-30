// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using CrissCross.SettingsStorage;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="SettingsFile"/>.</summary>
public sealed partial class SettingsFileTests
{
    /// <summary>The entries of the list that is read.</summary>
    private const int Entries = 6;

    /// <summary>A number with a fraction.</summary>
    private const double Fraction = 2.5D;

    /// <summary>Checks an identifier cannot leave the store folder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolveFilePath_OutsideTheFolder_Throws() =>
        await Assert.That(static () => SettingsFile.ResolveFilePath(Path.Combine(Path.GetTempPath(), "store"), Path.Combine("..", "other")))
            .Throws<ArgumentException>();

    /// <summary>Checks a missing folder has no identifiers and a missing file can be deleted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListIdsAndDelete_WorkOnAFolderOfTheirOwn()
    {
        var folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        await Assert.That(SettingsFile.ListIds(folder).Count).IsEqualTo(0);
        _ = Directory.CreateDirectory(folder);
        try
        {
            var file = SettingsFile.ResolveFilePath(folder, "window");
            SettingsFile.Delete(file);
            await File.WriteAllTextAsync(file, "[]");

            await Assert.That(SettingsFile.ListIds(folder).Count).IsEqualTo(1);
            await Assert.That(SettingsFile.ListIds(folder)[0]).IsEqualTo("window");
            SettingsFile.Delete(file);
            await Assert.That(File.Exists(file)).IsFalse();
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    /// <summary>Checks values of unknown type become plain .NET values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeserializeUnknown_GivesPlainValues()
    {
        using var document = JsonDocument.Parse("""{"a":[1,2.5,true,false,null,"x"]}""");
        var values = (Dictionary<string, object?>)SettingsFile.DeserializeUnknown(document.RootElement)!;
        var list = (List<object?>)values["a"]!;

        await Assert.That(list.Count).IsEqualTo(Entries);
        await Assert.That(list[0]).IsEqualTo(1L);
        await Assert.That(list[1]).IsEqualTo(Fraction);
        await Assert.That(list[4]).IsNull();
        await Assert.That(list[5]).IsEqualTo("x");
    }

    /// <summary>Checks text that is not valid Unicode is treated as absent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadText_WithALoneSurrogate_GivesNothing()
    {
        using var document = JsonDocument.Parse("\"\\ud800\"");

        await Assert.That(SettingsFile.ReadText(document.RootElement)).IsNull();
    }
}
