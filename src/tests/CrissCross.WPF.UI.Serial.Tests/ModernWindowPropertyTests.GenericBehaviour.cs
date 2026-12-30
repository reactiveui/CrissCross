// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the busy tracking, templating and names of the generic form.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>Verifies the busy indicator of the generic form follows the outstanding calls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_BusyCalls_DriveTheIndicator()
    {
        using GenericProbe window = new();
        var visible = Visibility.Collapsed;
        var status = string.Empty;
        using var first = window.Visible.Subscribe(new ActionObserver<Visibility>(x => visible = x));
        using var second = window.Status.Subscribe(new ActionObserver<string>(x => status = x));
        window.IsBusy("load", true, "Loading");
        var busy = visible == Visibility.Visible && status == "Loading" && window.BusyCalls.Count == 1;
        window.IsBusy("load", false);
        await Assert.That(busy && visible == Visibility.Collapsed && status.Length == 0).IsTrue();
    }

    /// <summary>Verifies the generic form prepares its template and releases itself once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_OnApplyTemplate_PreparesBackNavigation()
    {
        GenericProbe window = new() { Name = "generic" };
        _ = window.ApplyTemplate();
        window.OnApplyTemplate();
        window.ThemeChanged("Dark");
        var ready = window.BrowseBack is not null && window.CanNavigateBack is not null && !window.IsDisposed;
        window.Close();
        window.Dispose();
        window.Dispose();
        await Assert.That(ready && window.IsDisposed).IsTrue();
    }

    /// <summary>Verifies the collections XAML fills stay the ones the properties return.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_Collections_AreReadBack()
    {
        using ModernWindow<GenericModel> window = new();
        await Assert.That(window.AppBarLeft.Count == 0
            && window.AppBarRight.Count == 0
            && window.ForegroundContent.Count == 0
            && window.MainMenu.Count == 0
            && window.NavBar.Count == 0
            && window.NavBarLeft.Count == 0
            && window.StatusBar.Count == 0
            && window.BindingRoot is null == window.ViewModel is null).IsTrue();
    }

    /// <summary>The host name is the name every navigation contract of both forms reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostName_NamesTheNavigationHost()
    {
        using ModernWindow plain = new() { Name = "plain" };
        using ModernWindow<GenericModel> generic = new() { Name = "typed" };
        Gen.String[Gen.Char.AlphaNumeric, 1, 8].Sample(
            name =>
            {
                plain.HostName = name;
                generic.HostName = name;
                return plain.HostName == name
                    && generic.HostName == name
                    && ((ISetNavigation)plain).Name == name
                    && ((IUseNavigation)generic).Name == name
                    && ((INavigationHostWindow)generic).Name == name;
            },
            threads: 1);
        await Assert.That(((ICanShowMessages)plain).Owner == "plain" && ((ICanShowMessages)generic).Owner == "typed").IsTrue();
    }

    /// <summary>A generic window that exposes its busy status.</summary>
    private sealed class GenericProbe : ModernWindow<GenericModel>
    {
        /// <summary>Gets the busy visibility.</summary>
        internal IObservable<Visibility> Visible => BusyVisibility;

        /// <summary>Gets the busy status text.</summary>
        internal IObservable<string> Status => BusyStatusText;
    }
}
