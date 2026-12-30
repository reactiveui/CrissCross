// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net;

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

/// <summary>Checks where <c>JsonFileStore</c> puts its files and how it reads damaged addresses.</summary>
public sealed partial class JsonFileStorePropertyTests
{
    /// <summary>A store folder that is not named is the current folder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolveFilePath_WithoutAFolderUsesTheCurrentOne() =>
        await Assert.That(JsonFileStore.ResolveFilePath(string.Empty, Id)).IsEqualTo(Path.GetFullPath($"{Id}.json"));

    /// <summary>A saved address that is not the text of an address is read as nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetData_WithADamagedAddress_GivesNothing()
    {
        var type = typeof(IPAddress).AssemblyQualifiedName;
        string[] damaged = ["5", "\"\"", "\"not an address\""];
        foreach (var value in damaged)
        {
            var content = $"[{{\"Type\":\"{type}\",\"Name\":\"{ValueName}\",\"Value\":{value}}}]";

            await Assert.That(InFolder(store =>
            {
                store.AllowType(typeof(IPAddress));
                Write(store, content);
                return store.GetData(Id)[ValueName] is null;
            })).IsTrue();
        }
    }
}
