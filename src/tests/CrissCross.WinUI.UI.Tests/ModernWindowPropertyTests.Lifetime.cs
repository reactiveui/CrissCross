// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
using ModernWindow = CrissCross.Reactive.WinUI.UI.ModernWindow;
using Subject = CrissCross.Reactive.WinUI.UI.ModernWindow<CrissCross.Reactive.WinUI.UI.Tests.GenericWindowModel>;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ReactiveUI;
using ModernWindow = CrissCross.WinUI.UI.ModernWindow;
using Subject = CrissCross.WinUI.UI.ModernWindow<CrissCross.WinUI.UI.Tests.GenericWindowModel>;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the activation and the closing of the modern windows.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>A window reports its activation and deactivation, and gets a view model on the first activation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericWindow_ApplyActivation_ReportsBothAndMakesTheViewModel()
    {
        var window = OpenedWindows.Track(new Subject());
        var heard = string.Empty;
        using var activated = ((ICanActivate)window).Activated.Subscribe(_ => heard += "on ");
        using var deactivated = ((ICanActivate)window).Deactivated.Subscribe(_ => heard += "off ");

        Subject.ApplyActivation(window, true);
        Subject.ApplyActivation(window, false);

        await Assert.That(heard).IsEqualTo("on off ");
        await Assert.That(window.ViewModel).IsNotNull();
    }

    /// <summary>Showing a window activates it, which gives it a view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericWindow_Activate_MakesTheViewModel()
    {
        var window = OpenedWindows.Track(new Subject());

        window.Activate();
        var made = await TestWindow.WaitUntil(() => window.ViewModel is not null);

        await Assert.That(made).IsTrue();
    }

    /// <summary>A close that a handler canceled releases nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CompleteClose_WhenCanceled_KeepsTheWindow()
    {
        var generic = OpenedWindows.Track(new Subject());
        var plain = OpenedWindows.Track(new ModernWindow());

        Subject.CompleteClose(generic, true);
        ModernWindow.CompleteClose(plain, true);

        await Assert.That(generic.IsDisposed).IsFalse();
        await Assert.That(plain.IsDisposed).IsFalse();
    }

    /// <summary>A missing title shows as an empty one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_Null_IsShownAsEmpty()
    {
        var generic = OpenedWindows.Track(new Subject { Title = "Before" });
        var plain = OpenedWindows.Track(new ModernWindow { Title = "Before" });

        generic.Title = null!;
        plain.Title = null!;

        await Assert.That(generic.Chrome.Title).IsEqualTo(string.Empty);
        await Assert.That(plain.Chrome.Title).IsEqualTo(string.Empty);
    }

    /// <summary>The navigation and activation interfaces of a window share its route and its activation reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Interfaces_OfAPlainWindow_AreThoseOfItsFrame()
    {
        var window = OpenedWindows.Track(new ModernWindow { HostName = $"route-{Guid.NewGuid():n}" });
        var heard = string.Empty;
        using var activated = ((ICanActivate)window).Activated.Subscribe(_ => heard += "on ");
        using var deactivated = ((ICanActivate)window).Deactivated.Subscribe(_ => heard += "off ");
        var route = ((ISetNavigation)window).Name;

        ModernWindow.ApplyActivation(window, true);
        ModernWindow.ApplyActivation(window, false);

        await Assert.That(((IUseNavigation)window).Name).IsEqualTo(route);
        await Assert.That(((INavigationHostWindow)window).Name).IsEqualTo(route);
        await Assert.That(((IUseHostedNavigation)window).Name).IsEqualTo(route);
        await Assert.That(heard).IsEqualTo("on off ");
    }
}
