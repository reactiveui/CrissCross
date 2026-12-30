// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Storage;
using IStore = CrissCross.Reactive.WinUI.UI.Storage.IStore;
using JsonFileStore = CrissCross.Reactive.WinUI.UI.Storage.JsonFileStore;
using Tracker = CrissCross.Reactive.WinUI.UI.Tracker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Storage;
using IStore = CrissCross.WinUI.UI.Storage.IStore;
using JsonFileStore = CrissCross.WinUI.UI.Storage.JsonFileStore;
using Tracker = CrissCross.WinUI.UI.Tracker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Tracker"/>.</summary>
public sealed class TrackerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Tracker(),
                SettingCheck.Of<Tracker, IStore>(
                    nameof(Tracker.Store),
                    Gen.Const(static () => (IStore)new JsonFileStore()),
                    static (owner, value) => owner.Store = value,
                    static owner => owner.Store)) > 0)).IsTrue();
}
