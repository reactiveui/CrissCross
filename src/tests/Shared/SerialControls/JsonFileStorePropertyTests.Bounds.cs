// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Storage;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks a file store follows the size limit of its own, or the default every store shares.</summary>
public sealed class JsonFileStorePropertyTests
{
    /// <summary>The number of folders tried.</summary>
    private const int Folders = 40;

    /// <summary>The longest text saved.</summary>
    private const int LongestText = 200;

    /// <summary>The name the value is saved under.</summary>
    private const string Key = "text";

    /// <summary>The identifier that is saved.</summary>
    private const string Id = "one";

    /// <summary>Verifies a file longer than the limit is neither written nor read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Files_StayWithinTheLimit()
    {
        Gen.Select(Gen.Int[0, LongestText], Gen.Bool, Drawn.Of).Sample(
            static (length, byDefault) =>
            {
                var folder = Path.Combine(Path.GetTempPath(), $"crisscross{Guid.NewGuid():N}");
                var before = ControlResourceLimits.Default;
                try
                {
                    var values = new Dictionary<string, object?> { [Key] = new string('x', length) };
                    var store = new JsonFileStore(folder);
                    store.SetData(Id, values);
                    var size = new FileInfo(Path.Combine(folder, $"{Id}.json")).Length;
                    ControlResourceLimits within = new() { MaximumSettingsFileBytes = size };
                    ControlResourceLimits past = new() { MaximumSettingsFileBytes = size - 1 };

                    Limit(store, within, byDefault);
                    store.SetData(Id, values);
                    var read = store.GetData(Id).Count == 1;
                    Limit(store, past, byDefault);
                    var refused = false;
                    try
                    {
                        store.SetData(Id, values);
                    }
                    catch (IOException)
                    {
                        refused = true;
                    }

                    var unread = store.GetData(Id).Count == 0;
                    return read && refused && unread && new FileInfo(Path.Combine(folder, $"{Id}.json")).Length == size;
                }
                finally
                {
                    ControlResourceLimits.Default = before;
                    Directory.Delete(folder, true);
                }
            },
            iter: Folders,
            threads: 1);
        await Task.CompletedTask;
    }

    /// <summary>Sets the limits of a store, or the default it follows.</summary>
    /// <param name="store">The store.</param>
    /// <param name="limits">The limits.</param>
    /// <param name="byDefault">Whether to set the default.</param>
    private static void Limit(JsonFileStore store, ControlResourceLimits limits, bool byDefault)
    {
        if (byDefault)
        {
            ControlResourceLimits.Default = limits;
            return;
        }

        store.ResourceLimits = limits;
    }
}
