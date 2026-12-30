// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
using CrissCross.Reactive.Avalonia.UI.Storage;
using BarControl = CrissCross.Reactive.Avalonia.UI.Controls.AppBar;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
using CrissCross.Avalonia.UI.Storage;
using BarControl = CrissCross.Avalonia.UI.Controls.AppBar;
#endif
using static CrissCross.Avalonia.UI.Tests.AbsentPartPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>JsonFileStore</c>.</summary>
public sealed class JsonFileStorePropertyTests
{
    /// <summary>Checks only file, permission and format errors count as a file that cannot be read, and unnamed types are not kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Settings_IgnoreOnlyUnreadableFilesAndUnnamedTypes()
    {
        Exception[] unreadable = [new IOException(), new UnauthorizedAccessException(), new System.Text.Json.JsonException()];
        Exception[] faults = [new TimeoutException(), new InvalidOperationException(), new NotSupportedException()];

        Gen.Select(Gen.Int[0, unreadable.Length - 1], Gen.Int[0, faults.Length - 1], Drawn.Of).Sample(
            (held, fault) => JsonFileStore.IsUnreadable(unreadable[held]) && !JsonFileStore.IsUnreadable(faults[fault]),
            iter: Samples,
            threads: 1);

        var types = new StoredTypes();
        await Assert.That(() => types.Add(null, typeof(int))).ThrowsNothing();
    }

    /// <summary>Checks a saved address which is not one in the file reads as none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Settings_ReadAnAddressThatIsNotOneAsNone()
    {
        const string key = "address";
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var store = new JsonFileStore(folder.FullName);
            string[] written = ["\"not an address\"", "7", "true"];
            store.SetData("id", new Dictionary<string, object?> { [key] = System.Net.IPAddress.Loopback });
            var path = Directory.GetFiles(folder.FullName)[0];
            var saved = await File.ReadAllTextAsync(path);

            Gen.Int[0, written.Length - 1].Sample(
                index =>
                {
                    File.WriteAllText(path, saved.Replace("\"127.0.0.1\"", written[index], StringComparison.Ordinal));
                    return store.GetData("id")[key] is null;
                },
                iter: Samples,
                threads: 1);

            await Assert.That(saved).Contains("127.0.0.1");
        }
        finally
        {
            folder.Delete(true);
        }
    }

    /// <summary>Checks the addresses .NET provides ready-made come back as they were saved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Settings_KeepTheReadyMadeAddresses()
    {
        const string key = "address";
        System.Net.IPAddress[] ready = [System.Net.IPAddress.Loopback, System.Net.IPAddress.Any, System.Net.IPAddress.Broadcast, System.Net.IPAddress.IPv6Loopback];
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            Gen.Int[0, ready.Length - 1].Sample(
                index =>
                {
                    new JsonFileStore(folder.FullName).SetData("id", new Dictionary<string, object?> { [key] = ready[index] });
                    return ready[index].Equals(new JsonFileStore(folder.FullName).GetData("id")[key]);
                },
                iter: Samples,
                threads: 1);

            await Assert.That(new JsonFileStore(folder.FullName).ListIds()).Contains("id");
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
