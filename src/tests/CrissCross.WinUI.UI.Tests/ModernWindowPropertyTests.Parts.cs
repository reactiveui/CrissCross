// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the parts, the busy calls and the view model of <see cref="ModernWindow"/>.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>The number of element collections of a window.</summary>
    private const int Collections = 7;

    /// <summary>The most elements one case adds.</summary>
    private const int MostElements = 14;

    /// <summary>Elements added to a collection of the window stay in that collection, in order, and reach its chrome.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ElementCollections_KeepWhatIsAdded() =>
        await Assert.That(static () => Gen.Int[0, Collections - 1].Array[0, MostElements].Sample(
                static targets =>
                {
                    using var window = OpenedWindows.Track(new PartsWindow());
                    var chrome = window.Chrome;
                    ObservableCollection<FrameworkElement>[] parts =
                        [window.AppBarLeft, window.AppBarRight, window.ForegroundContent, window.MainMenu, window.NavBar, window.NavBarLeft, window.StatusBar];
                    ObservableCollection<FrameworkElement>[] shown =
                        [chrome.AppBarLeft, chrome.AppBarRight, chrome.ForegroundContent, chrome.MainMenu, chrome.NavBar, chrome.NavBarLeft, chrome.StatusBar];
                    var model = new List<FrameworkElement>[Collections];
                    for (var i = 0; i < Collections; i++)
                    {
                        model[i] = [];
                    }

                    foreach (var target in targets)
                    {
                        var element = new Microsoft.UI.Xaml.Controls.Border();
                        parts[target].Add(element);
                        model[target].Add(element);
                    }

                    var holds = window.AppBarIsSticky == chrome.AppBarIsSticky;
                    for (var i = 0; holds && i < Collections; i++)
                    {
                        holds = ReferenceEquals(parts[i], shown[i]) && parts[i].SequenceEqual(model[i], ReferenceEqualityComparer.Instance);
                    }

                    window.Close();
                    return holds;
                },
                iter: 10,
                threads: 1)).ThrowsNothing();

    /// <summary>Busy calls are kept in the order they arrive, and a new window shows none.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task BusyCalls_KeepTheOrderTheyArrive() =>
        await Assert.That(static () => Gen.String[Gen.Char.AlphaNumeric, 1, 6].HashSet[0, 6].Sample(
                static names =>
                {
                    using var window = OpenedWindows.Track(new PartsWindow());
                    var holds = window.BusyCalls.Count == 0;
                    var model = new List<string>();
                    foreach (var name in names)
                    {
                        _ = window.BusyCalls.TryAdd(name, name);
                        model.Add(name);
                    }

                    holds &= window.BusyCalls.Keys.SequenceEqual(model);
                    window.Close();
                    return holds;
                },
                iter: 10,
                threads: 1)).ThrowsNothing();

    /// <summary>A theme name changes nothing by default, and disposing twice leaves the window disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeChangedAndDispose_LeaveAConsistentWindow() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(
                static (theme, managed) =>
                {
                    using var window = OpenedWindows.Track(new PartsWindow());
                    var name = window.Name;
                    window.ThemeChanged(theme);
                    var holds = window.Name == name && !window.IsDisposed;
                    window.Release(managed);
                    holds &= window.IsDisposed == managed;
                    window.Release(true);
                    holds &= window.IsDisposed;
                    window.Close();
                    return holds;
                },
                iter: 8,
                threads: 1)).ThrowsNothing();

    /// <summary>Activation gives a window without a view model one, and keeps a view model it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindingRoot_IsTheViewModel() =>
        await Assert.That(static () => Gen.Bool.Sample(
                static given =>
                {
                    using var window = OpenedWindows.Track(new ModelWindow());
                    var model = given ? new PartsViewModel() : null;
                    window.ViewModel = model;
                    var holds = ReferenceEquals(window.BindingRoot, model);
                    window.ActivateOnce();
                    holds &= window.BindingRoot is not null && ReferenceEquals(window.BindingRoot, window.ViewModel)
                        && (!given || ReferenceEquals(window.BindingRoot, model));
                    window.Close();
                    return holds;
                },
                iter: 6,
                threads: 1)).ThrowsNothing();

    /// <summary>A window whose protected members can be reached.</summary>
    private sealed class PartsWindow : ModernWindow
    {
        /// <summary>Disposes as a derived window would.</summary>
        /// <param name="disposing">Whether managed resources are released.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);
    }

    /// <summary>A view model of a window.</summary>
    private sealed class PartsViewModel : RxObject;

    /// <summary>A window with a view model.</summary>
    private sealed class ModelWindow : ModernWindow<PartsViewModel>
    {
        /// <summary>Activates as the window system would.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ActivateOnce() => OnActivated();
    }
}
