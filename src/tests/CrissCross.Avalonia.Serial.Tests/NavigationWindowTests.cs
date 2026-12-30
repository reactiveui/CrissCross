// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Threading;
using Splat;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using ReactiveUI.Binding.Reactive;
#else
using CrissCross.Avalonia;
using ReactiveUI;
using ReactiveUI.Binding;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks navigation windows name and show their frames.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaLocatorTestExecutor>]
public sealed class NavigationWindowTests
{
    /// <summary>The name of the window.</summary>
    private const string Main = "shown-main";

    /// <summary>The number of views shown by two requests.</summary>
    private const int TwoViews = 2;

    /// <summary>Checks a window shows its frame, and names it after itself until it is given a host name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Window_ShowsItsFrame()
    {
        const string other = "shown-other";
        var window = new NavigationWindow { Name = Main };
        await Assert.That(window.HostName).IsEqualTo(Main);
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var frame = window.NavigationFrame!;
            await Assert.That(TopLevel.GetTopLevel(frame)).IsSameReferenceAs(window);
            await Assert.That(frame.HostName).IsEqualTo(Main);
            await Assert.That(window.CanNavigateBack).IsNotNull();
            await Assert.That(frame.NavigateBackIsEnabled).IsTrue();
            window.NavigateBackIsEnabled = false;
            await Assert.That(frame.NavigateBackIsEnabled).IsFalse();

            window.HostName = other;
            await Assert.That(frame.HostName).IsEqualTo(other);
            window.HostName = " ";
            await Assert.That(frame.HostName).IsEqualTo(Main);
            await Assert.That(((ISetNavigation)window).Name).IsEqualTo(Main);
        }
        finally
        {
            window.Close();
        }

        await Assert.That(window.NavigationFrame!.IsDisposed).IsTrue();
    }

    /// <summary>Checks a window with an empty template still opens and navigates nowhere, and a later template shows the frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyTemplate_OpensAndALaterTemplateShowsTheFrame()
    {
        var name = UniqueName("frameless-window");
        var window = new NavigationWindow { Name = name, Template = new FuncControlTemplate<NavigationWindow>(static (_, _) => new Panel()) };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var frame = window.NavigationFrame!;
            var states = new List<bool?>();
            using var subscription = window.CanNavigateBack!.Subscribe(states.Add);

            await Assert.That(TopLevel.GetTopLevel(frame)).IsNull();
            await Assert.That(states).DoesNotContain(true);
            await Assert.That(() => window.ClearHistory()).ThrowsNothing();
            await Assert.That(() => window.NavigateBack()).ThrowsNothing();

            window.Template = new FuncControlTemplate<NavigationWindow>(static (_, scope) =>
            {
                var presenter = new ContentPresenter { Name = "PART_ContentPresenter" };
                scope.Register(presenter.Name, presenter);
                return presenter;
            });
            window.ApplyTemplate();
            Dispatcher.UIThread.RunJobs();

            await Assert.That(TopLevel.GetTopLevel(frame)).IsSameReferenceAs(window);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks showing a named window is enough for its frame to use that name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownWindow_NamesItsFrame()
    {
        const string shown = "shown-only";
        var window = new NavigationWindow { Name = shown };
        window.Show();
        try
        {
            await Assert.That(window.NavigationFrame!.HostName).IsEqualTo(shown);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a window gives its frame the host name and settings it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedWindow_ConfiguresItsFrame()
    {
        var name = UniqueName("window");
        var window = new TestNavigationWindow { HostName = name, NavigateBackIsEnabled = false };
        window.InitializeForTest();
        await Assert.That(window.NavigationFrame?.HostName).IsEqualTo(name);
        await Assert.That(window.NavigationFrame?.Name).IsEqualTo(name);
        await Assert.That(window.NavigationFrame!.NavigateBackIsEnabled).IsFalse();
        window.Close();
    }

    /// <summary>Checks a window without a name gets one of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnnamedWindow_GetsAHostName()
    {
        var window = new TestNavigationWindow();
        window.InitializeForTest();
        var hostName = ((IUseNavigation)window).Name;
        await Assert.That(hostName!).StartsWith("__crisscross_navhost_NavigationWindow_", StringComparison.Ordinal);
        await Assert.That(window.NavigationFrame?.HostName).IsEqualTo(hostName);
        window.Close();
    }

    /// <summary>Checks a host name set after the window closed is kept, without reviving the closed frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostNameSetAfterClosing_IsOnlyStored()
    {
        var window = new NavigationWindow();
        window.Show();
        window.Close();
        var closedName = window.NavigationFrame!.HostName;

        window.HostName = "after-closing";

        await Assert.That(window.HostName).IsEqualTo("after-closing");
        await Assert.That(window.NavigationFrame!.HostName).IsEqualTo(closedName);
    }

    /// <summary>Checks closing one of two windows whose frames share a visual name leaves the other registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task ClosingOneWindow_LeavesTheOtherHostRegistered()
    {
        const string visualName = "mainNavHost";
        var firstName = UniqueName("first");
        var secondName = UniqueName("second");
        var first = CreateWindow(firstName, visualName);
        var second = CreateWindow(secondName, visualName);
        try
        {
            AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
            AppLocator.CurrentMutable.RegisterConstant(new PageViewModel());
            first.SetMainNavigationHost(first.NavigationFrame!);
            second.SetMainNavigationHost(second.NavigationFrame!);
            first.NavigateToView(new NavigationKeyRequest<PageViewModel>());
            second.CloseForTest();
            first.NavigateToView(new NavigationKeyRequest<PageViewModel>());
            first.CloseForTest();
            await Assert.That(first.NavigationFrame!.HostName).IsEqualTo(firstName);
            await Assert.That(second.NavigationFrame!.HostName).IsEqualTo(secondName);
            await Assert.That(first.NavigationFrame!.NavigationStack.Count).IsEqualTo(TwoViews);
            await Assert.That(second.NavigationFrame!.NavigationStack).IsEmpty();
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
        }
    }

    /// <summary>Checks typed windows share the one view model property of the untyped window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedWindows_UseNonGenericPropertyOwner()
    {
        var first = new NavigationWindow<PageViewModel>();
        var second = new NavigationWindow<OtherViewModel>();
        var firstModel = new PageViewModel();
        var secondModel = new OtherViewModel();
        first.ViewModel = firstModel;
        _ = second.SetValue(NavigationWindow.ViewModelProperty, secondModel);

        await Assert.That(NavigationWindow.ViewModelProperty.OwnerType).IsEqualTo(typeof(NavigationWindow));
        await Assert.That(first.GetValue(NavigationWindow.ViewModelProperty)).IsSameReferenceAs(firstModel);
        await Assert.That(second.ViewModel).IsSameReferenceAs(secondModel);
        await Assert.That(((IViewFor)first).ViewModel).IsSameReferenceAs(firstModel);
        ((IViewFor)first).ViewModel = null;
        await Assert.That(first.ViewModel).IsNull();
        first.Close();
        second.Close();
    }

    /// <summary>Checks a typed window or control makes its view model when it is shown, and keeps one it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedWindow_KeepsAGivenViewModel()
    {
        var given = new PageViewModel();
        var window = new NavigationWindow<PageViewModel>();
        IViewFor view = window;
        view.ViewModel = given;
        window.Show();
        await Assert.That(window.BindingRoot).IsSameReferenceAs(given);
        await Assert.That(view.ViewModel).IsSameReferenceAs(given);
        window.Close();
    }

    /// <summary>Checks a typed window that was given no view model has one by the time its opened event is raised.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownTypedWindow_MakesItsViewModel()
    {
        var window = new NavigationWindow<PageViewModel>();
        PageViewModel? seen = null;
        window.Opened += (_, _) => seen = window.ViewModel;
        window.Show();
        try
        {
            await Assert.That(window.BindingRoot).IsNotNull();
            await Assert.That(seen).IsSameReferenceAs(window.BindingRoot);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a window whose frame was cleared reports no back state, keeps the names it is given, and closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowWithoutAFrame_StillNamesItselfAndCloses()
    {
        var window = new NavigationWindow { Name = Main };
        window.Show();
        _ = window.SetValue(NavigationWindow.NavigationFrameProperty, null);

        await Assert.That(window.NavigationFrame).IsNull();
        await Assert.That(window.CanNavigateBack).IsNull();
        window.HostName = " ";
        await Assert.That(window.HostName).IsEqualTo(Main);
        window.HostName = "stored-name";
        await Assert.That(window.HostName).IsEqualTo("stored-name");
        window.NavigateBackIsEnabled = false;
        window.Close();
        await Assert.That(window.IsVisible).IsFalse();
    }

    /// <summary>Checks a frame given to a window takes its host name, and one given to another element does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GivenFrame_IsNamedOnlyByAWindow()
    {
        var name = UniqueName("given-window");
        var window = new NavigationWindow { HostName = name };
        using var forWindow = new ViewModelRoutedViewHost();
        using var forOther = new ViewModelRoutedViewHost();

        _ = new Border().SetValue(NavigationWindow.NavigationFrameProperty, forOther);
        _ = window.SetValue(NavigationWindow.NavigationFrameProperty, forWindow);

        await Assert.That(forOther.HostName).IsEmpty();
        await Assert.That(forWindow.HostName).IsEqualTo(name);
        window.Close();
    }

    /// <summary>Checks a typed window names and configures its frame as an untyped window does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedWindow_NamesAndConfiguresItsFrame()
    {
        var name = UniqueName("typed-window");
        var other = UniqueName("typed-other");
        var window = new TestTypedNavigationWindow { Name = name };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var frame = window.NavigationFrame!;
            await Assert.That(window.HostName).IsEqualTo(name);
            await Assert.That(window.CanNavigateBack).IsNotNull();
            window.NavigateBackIsEnabled = false;
            await Assert.That(frame.NavigateBackIsEnabled).IsFalse();

            window.HostName = other;
            await Assert.That(frame.HostName).IsEqualTo(other);
            window.HostName = " ";
            await Assert.That(((ISetNavigation)window).Name).IsEqualTo(name);
            await Assert.That(((IUseNavigation)window).Name).IsEqualTo(name);
            await Assert.That(((INavigationHostControl)window).Name).IsEqualTo(name);
            await Assert.That(window.Register(null!)).IsFalse();
        }
        finally
        {
            window.Close();
        }

        window.HostName = other;
        await Assert.That(window.HostName).IsEqualTo(other);
    }

    /// <summary>Checks a typed window whose frame was cleared reports no back state and keeps the names it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedWindowWithoutAFrame_StillNamesItself()
    {
        var window = new NavigationWindow<PageViewModel>();
        _ = window.SetValue(NavigationWindow<PageViewModel>.NavigationFrameProperty, null);

        await Assert.That(window.CanNavigateBack).IsNull();
        window.HostName = " ";
        await Assert.That(window.HostName).IsNull();
        window.Name = Main;
        await Assert.That(window.HostName).IsEqualTo(Main);
        window.Close();
    }

    /// <summary>Checks each window answers to its host name through the hosting contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostContract_GivesTheHostName()
    {
        var name = UniqueName("contract-window");
        var window = new NavigationWindow { HostName = name };

        await Assert.That(((INavigationHostControl)window).Name).IsEqualTo(name);
        window.Close();
    }

    /// <summary>Checks a missing presenter is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingPresenter_IsRefused() =>
        await Assert.That(new TestNavigationWindow().Register(null!)).IsFalse();

    /// <summary>Creates a window whose frame has a visual name of its own.</summary>
    /// <param name="hostName">The host name.</param>
    /// <param name="visualName">The name of the frame.</param>
    /// <returns>The window.</returns>
    private static TestNavigationWindow CreateWindow(string hostName, string visualName)
    {
        var window = new TestNavigationWindow { HostName = hostName };
        window.InitializeForTest();
        var frame = window.NavigationFrame!;
        frame.Name = visualName;
        frame.HostName = visualName;
        frame.ViewLocator = new PageViewLocator();
        return window;
    }
}
