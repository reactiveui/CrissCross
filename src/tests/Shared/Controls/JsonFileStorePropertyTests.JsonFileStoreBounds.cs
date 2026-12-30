// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json.Serialization.Metadata;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Storage;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>JsonFileStore</c>.</summary>
public sealed partial class JsonFileStorePropertyTests
{
    /// <summary>The most parts an identifier is made of.</summary>
    private const int MostParts = 4;

    /// <summary>The number of folders tried.</summary>
    private const int Folders = 40;

    /// <summary>The name the value is saved under.</summary>
    private const string Key = "text";

    /// <summary>The parts identifiers are made of, including ones that climb out and a sibling with the same start.</summary>
    private static readonly string[] Parts = ["a", "b", "..", ".", "store-other", "store"];

    /// <summary>Verifies an identifier is accepted exactly when its file lies inside the store folder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Identifiers_StayInsideTheFolder()
    {
        Gen.Select(Gen.Int[0, Parts.Length - 1].Array[1, MostParts], Gen.Bool, Drawn.Of).Sample(
            static (picks, rooted) =>
            {
                var root = Path.Combine(Path.GetTempPath(), $"crisscross{Guid.NewGuid():N}");
                var folder = Path.Combine(root, "store");
                try
                {
                    var id = string.Join(Path.DirectorySeparatorChar, Array.ConvertAll(picks, static pick => Parts[pick]));
                    if (rooted)
                    {
                        id = Path.Combine(root, id);
                    }

                    var file = Path.GetFullPath(Path.Combine(folder, $"{id}.json"));
                    var inside = file.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.Ordinal);
                    var store = new JsonFileStore(folder);
                    var saved = !Refused(() => store.SetData(id, new Dictionary<string, object?> { [Key] = id }));
                    var read = !Refused(() => _ = store.GetData(id));
                    var kept = !inside || Equals(store.GetData(id)[Key], id);
                    var cleared = !Refused(() => store.ClearData(id));
                    return saved == inside && read == inside && cleared == inside && kept
                        && (inside || !File.Exists(file));
                }
                finally
                {
                    if (Directory.Exists(root))
                    {
                        Directory.Delete(root, true);
                    }
                }
            },
            iter: Folders);
        await Task.CompletedTask;
    }

    /// <summary>Gets whether an identifier is refused.</summary>
    /// <param name="work">What uses the identifier.</param>
    /// <returns>True when it throws an argument exception.</returns>
    private static bool Refused(Action work)
    {
        try
        {
            work();
            return false;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }
}
