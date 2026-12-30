// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using ReactiveUI.Binding;
using Splat;
using TUnit.Core.Executors;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Exercises the navigation windows.</summary>
[TestExecutor<WpfNavigationTestExecutor>]
public sealed class NavigationWindowTests
{
    /// <summary>The name of the window that is renamed.</summary>
    private const string InitialName = "NamedNavigationWindow";

    /// <summary>The name of the window whose host name is overridden.</summary>
    private const string WindowName = "WindowName";

    /// <summary>Verifies the template supplies a host registered under the window name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_NamedWindow_RegistersTheHostUnderTheName()
    {
        var window = new NavigationWindow { Name = InitialName };
        window.Show();
        var host = window.NavigationFrame;
        var hostName = host.HostName;
        var canNavigateBack = window.CanNavigateBack;
        var setName = ((ISetNavigation)window).Name;
        var useName = ((IUseNavigation)window).Name;
        window.HostName = "RenamedNavigationWindow";
        var renamed = host.HostName;
        window.Close();

        await Assert.That(hostName).IsEqualTo(InitialName);
        await Assert.That(canNavigateBack).IsNotNull();
        await Assert.That(setName).IsEqualTo(InitialName);
        await Assert.That(useName).IsEqualTo(InitialName);
        await Assert.That(renamed).IsEqualTo("RenamedNavigationWindow");
    }

    /// <summary>Verifies closing a window releases its host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClosed_ShownWindow_ReleasesItsHost()
    {
        var window = new NavigationWindow { Name = "ClosingNavigationWindow" };
        window.Show();
        var hostName = window.NavigationFrame.HostName;
        var before = HostOwner.IsRegistered(hostName);
        window.Close();
        var after = HostOwner.IsRegistered(hostName);

        await Assert.That(before).IsTrue();
        await Assert.That(after).IsFalse();
    }

    /// <summary>Verifies a name set before the template wins, and a blank one falls back to the window name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostName_BeforeTheTemplate_IsKeptUnlessBlank()
    {
        var window = new NavigationWindow { Name = WindowName };
        var initial = window.HostName;
        window.HostName = "Chosen";
        var chosen = window.HostName;
        window.HostName = " ";
        var cleared = window.HostName;
        window.Close();

        await Assert.That(initial).IsEqualTo(WindowName);
        await Assert.That(chosen).IsEqualTo("Chosen");
        await Assert.That(cleared).IsEqualTo(WindowName);
    }

    /// <summary>Verifies a window whose template has no host opens, cannot go back and reports why it cannot navigate.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_TemplateWithoutTheHost_OpensWithoutNavigation()
    {
        var window = new NavigationWindow { Name = "FramelessWindow", Template = new(typeof(NavigationWindow)) { VisualTree = new(typeof(Grid)) } };
        window.Show();
        window.HostName = "FramelessHost";
        var frame = window.NavigationFrame;
        var states = new List<bool?>();
        using var subscription = window.CanNavigateBack.Subscribe(states.Add);
        var failure = Assert.Throws<Exception>(() => window.ClearHistory());
        window.Close();

        await Assert.That(frame).IsNull();
        await Assert.That(states.Count).IsEqualTo(1);
        await Assert.That(states[0]).IsFalse();
        await Assert.That(failure.Message).Contains("NavigationFrame part");
    }

    /// <summary>Verifies a window with no template at all carries on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_NoTemplate_HasNoHost()
    {
        var window = new NavigationWindow { Template = null };

        window.OnApplyTemplate();
        var frame = window.NavigationFrame;
        window.Close();

        await Assert.That(frame).IsNull();
    }

    /// <summary>Verifies a template applied later that has the host registers it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_HostInALaterTemplate_IsRegistered()
    {
        const string LaterName = "LaterTemplateWindow";
        var window = new NavigationWindow { Name = LaterName, Template = new(typeof(NavigationWindow)) { VisualTree = new(typeof(Grid)) } };
        _ = window.ApplyTemplate();

        window.Template = new(typeof(NavigationWindow)) { VisualTree = new(typeof(ViewModelRoutedViewHost), "NavigationFrame") };
        _ = window.ApplyTemplate();
        var hostName = window.NavigationFrame?.HostName;
        var registered = HostOwner.IsRegistered(LaterName);
        window.Close();

        await Assert.That(hostName).IsEqualTo(LaterName);
        await Assert.That(registered).IsTrue();
    }

    /// <summary>Verifies a custom template's host is named and registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_CustomTemplate_NamesTheHost()
    {
        const string CustomName = "CustomTemplateWindow";
        var window = new NavigationWindow { Name = CustomName, Template = new(typeof(NavigationWindow)) { VisualTree = new(typeof(ViewModelRoutedViewHost), "NavigationFrame") } };

        _ = window.ApplyTemplate();
        var name = window.NavigationFrame.Name;
        var hostName = window.NavigationFrame.HostName;
        window.Close();

        await Assert.That(name).IsNotEmpty();
        await Assert.That(hostName).IsEqualTo(CustomName);
    }

    /// <summary>Verifies the defaults, and that closing an untemplated window is safe.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_NewWindow_HasDefaults()
    {
        var window = new NavigationWindow();
        var enabled = window.NavigateBackIsEnabled;
        var transition = window.Transition;
        var frame = window.NavigationFrame;
        window.Close();

        await Assert.That(enabled).IsTrue();
        await Assert.That(transition).IsEqualTo(TransitionType.Fade);
        await Assert.That(frame).IsNull();
    }

    /// <summary>Verifies a typed window takes the host template, registers its frame and follows its settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedWindow_Shown_RegistersItsHostUnderTheName()
    {
        const string typedName = "TypedNavigationWindow";
        var window = new NavigationWindow<TestViewModel> { Name = typedName };
        var before = window.CanNavigateBack;
        window.Show();
        var host = window.NavigationFrame;
        var after = window.CanNavigateBack;
        window.NavigateBackIsEnabled = false;
        window.Transition = TransitionType.Move;
        var enabled = window.NavigateBackIsEnabled;
        var transition = window.Transition;
        var names = new[]
        {
            host.HostName,
            window.HostName,
            ((ISetNavigation)window).Name,
            ((IUseNavigation)window).Name,
            ((INavigationHostWindow)window).Name,
        };
        window.HostName = "RenamedTypedWindow";
        var renamed = host.HostName;
        window.HostName = " ";
        var cleared = window.HostName;
        window.Close();

        await Assert.That(before).IsNotNull();
        await Assert.That(after).IsNotNull();
        await Assert.That(enabled).IsFalse();
        await Assert.That(transition).IsEqualTo(TransitionType.Move);
        await Assert.That(Array.TrueForAll(names, static name => name == typedName)).IsTrue();
        await Assert.That(renamed).IsEqualTo("RenamedTypedWindow");
        await Assert.That(cleared).IsEqualTo(typedName);
    }

    /// <summary>Verifies a typed window whose template has no host keeps its name and closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedWindow_TemplateWithoutTheHost_KeepsItsName()
    {
        var window = new NavigationWindow<TestViewModel> { Template = new(typeof(Window)) { VisualTree = new(typeof(Grid)) } };
        _ = window.ApplyTemplate();
        window.OnApplyTemplate();
        window.Name = "FramelessTypedWindow";
        var fallback = window.HostName;
        window.HostName = "FramelessTypedHost";
        var hostName = window.HostName;
        var frame = window.NavigationFrame;
        window.Close();

        await Assert.That(frame).IsNull();
        await Assert.That(fallback).IsEqualTo("FramelessTypedWindow");
        await Assert.That(hostName).IsEqualTo("FramelessTypedHost");
    }

    /// <summary>Verifies each window answers to its host name through the hosting contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostContract_GivesTheHostName()
    {
        var window = new NavigationWindow { HostName = "ContractHost" };
        var name = ((INavigationHostWindow)window).Name;
        window.Close();

        await Assert.That(name).IsEqualTo("ContractHost");
    }

    /// <summary>Verifies the typed window stores its view model through both properties.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_SetThroughEitherProperty_IsTheBindingRoot()
    {
        var window = new NavigationWindow<TestViewModel>();
        var initial = window.BindingRoot;
        var first = new TestViewModel();
        var second = new TestViewModel();
        window.ViewModel = first;
        var fromTyped = ((IViewFor)window).ViewModel;
        ((IViewFor)window).ViewModel = second;
        var root = window.BindingRoot;
        window.Close();

        await Assert.That(initial).IsNull();
        await Assert.That(fromTyped).IsSameReferenceAs(first);
        await Assert.That(root).IsSameReferenceAs(second);
    }

    /// <summary>Verifies activation takes the view model from the service locator, or creates one.</summary>
    /// <param name="register">Whether a view model is registered.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Activation_NoViewModel_SuppliesOne(bool register)
    {
        var registered = new TestViewModel();
        if (register)
        {
            AppLocator.CurrentMutable.RegisterConstant(registered);
        }

        var window = new NavigationWindow<TestViewModel>();
        window.Show();
        WpfTestPump.Drain();
        var viewModel = window.ViewModel;
        window.Close();

        await Assert.That(viewModel).IsNotNull();
        await Assert.That(ReferenceEquals(viewModel, registered)).IsEqualTo(register);
    }
}
