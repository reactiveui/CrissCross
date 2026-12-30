// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Splat;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;
#else
using CrissCross.Avalonia;
using IViewFor = ReactiveUI.Binding.IViewFor;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks navigation user controls name and show their frames.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaLocatorTestExecutor>]
public sealed class NavigationUserControlTests
{
    /// <summary>The name of the control.</summary>
    private const string Main = "shown-control";

    /// <summary>Checks initialization uses the control's existing name for the host and navigation frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_WhenControlHasName_UsesExistingNameForNavigationHost()
    {
        var name = UniqueName("control");
        var control = new TestNavigationUserControl { Name = name };

        control.InitializeForTest();

        await Assert.That(control.Name).IsEqualTo(name);
        await Assert.That(((IUseNavigation)control).Name).IsEqualTo(name);
        await Assert.That(control.NavigationFrame?.HostName).IsEqualTo(name);
        await Assert.That(control.NavigationFrame?.Name).IsEqualTo(name);
    }

    /// <summary>Checks an unnamed control gets a generated host name without changing its element name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_WhenControlHasNoName_UsesGeneratedHostNameWithoutSettingElementName()
    {
        var control = new TestNavigationUserControl();

        control.InitializeForTest();

        var hostName = ((IUseNavigation)control).Name;

        await Assert.That(control.Name).IsNull();
        await Assert.That(hostName!).StartsWith("__crisscross_navhost_NavigationUserControl_", StringComparison.Ordinal);
        await Assert.That(control.NavigationFrame?.HostName).IsEqualTo(hostName);
        await Assert.That(control.NavigationFrame?.Name).IsEqualTo(hostName);
    }

    /// <summary>Checks a control with an empty template still loads and navigates nowhere, and a later template shows the frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyTemplate_LoadsAndALaterTemplateShowsTheFrame()
    {
        var name = UniqueName("frameless-control");
        var control = new NavigationUserControl { Name = name, Template = new FuncControlTemplate<NavigationUserControl>(static (_, _) => new Panel()) };
        using var host = new ControlHost(control);
        var frame = control.NavigationFrame!;

        await Assert.That(frame.GetVisualAncestors()).DoesNotContain(control);
        await Assert.That(() => control.ClearHistory()).ThrowsNothing();
        await Assert.That(() => control.NavigateBack()).ThrowsNothing();

        control.Template = new FuncControlTemplate<NavigationUserControl>(static (_, scope) =>
        {
            var presenter = new ContentPresenter { Name = "PART_ContentPresenter" };
            scope.Register(presenter.Name, presenter);
            return presenter;
        });
        control.ApplyTemplate();
        Dispatcher.UIThread.RunJobs();

        await Assert.That(frame.GetVisualAncestors()).Contains(control);
    }

    /// <summary>Checks a control shows its frame under its own name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Control_ShowsItsFrame()
    {
        var control = new NavigationUserControl { Name = Main, NavigateBackIsEnabled = false };
        await Assert.That(control.CanNavigateBack).IsNull();
        using var host = new ControlHost(control);
        var frame = control.NavigationFrame!;
        await Assert.That(frame.GetVisualAncestors()).Contains(control);
        await Assert.That(frame.HostName).IsEqualTo(Main);
        await Assert.That(frame.NavigateBackIsEnabled).IsFalse();
        await Assert.That(control.CanNavigateBack).IsNotNull();
        await Assert.That(((ISetNavigation)control).Name).IsEqualTo(Main);
        await Assert.That(((IUseNavigation)control).Name).IsEqualTo(Main);
    }

    /// <summary>Checks a frame given to a control takes its name, and one given to another element does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GivenFrame_IsNamedOnlyByAControl()
    {
        var name = UniqueName("given-control");
        var control = new NavigationUserControl { Name = name };
        using var forControl = new ViewModelRoutedViewHost();
        using var forOther = new ViewModelRoutedViewHost();

        _ = new Border().SetValue(NavigationUserControl.NavigationFrameProperty, forOther);
        _ = control.SetValue(NavigationUserControl.NavigationFrameProperty, forControl);
        _ = control.SetValue(NavigationUserControl.NavigationFrameProperty, null);

        await Assert.That(forOther.HostName).IsEmpty();
        await Assert.That(forControl.HostName).IsEqualTo(name);
        await Assert.That(control.CanNavigateBack).IsNull();
    }

    /// <summary>Checks a control that has not been initialized is known by its own name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UninitializedControl_IsKnownByItsName()
    {
        var control = new NavigationUserControl { Name = Main };

        await Assert.That(control.NavigationFrame).IsNull();
        await Assert.That(((ISetNavigation)control).Name).IsEqualTo(Main);
        await Assert.That(((IUseNavigation)control).Name).IsEqualTo(Main);
    }

    /// <summary>Checks a missing presenter is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingPresenter_IsRefused() =>
        await Assert.That(new TestNavigationUserControl().Register(null!)).IsFalse();

    /// <summary>Checks a typed control names and configures its frame as an untyped control does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedControl_NamesAndConfiguresItsFrame()
    {
        var control = new TestTypedNavigationUserControl();
        control.InitializeForTest();
        var frame = control.NavigationFrame!;

        await Assert.That(control.CanNavigateBack).IsNotNull();
        control.NavigateBackIsEnabled = false;
        await Assert.That(control.NavigateBackIsEnabled).IsFalse();
        await Assert.That(((ISetNavigation)control).Name).IsEqualTo(frame.HostName);
        await Assert.That(((IUseNavigation)control).Name).IsEqualTo(frame.HostName);
        await Assert.That(((INavigationHostControl)control).Name).IsEqualTo(frame.HostName);
        await Assert.That(control.Register(null!)).IsFalse();
    }

    /// <summary>Checks a control with no frame yet answers to its own name and reports no back state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlBeforeInitialization_AnswersToItsOwnName()
    {
        const string name = "not-initialized";
        var typed = new NavigationUserControl<PageViewModel> { Name = name };
        var control = new NavigationUserControl { Name = name };

        await Assert.That(typed.CanNavigateBack).IsNull();
        await Assert.That(((ISetNavigation)typed).Name).IsEqualTo(name);
        await Assert.That(((IUseNavigation)typed).Name).IsEqualTo(name);
        await Assert.That(((INavigationHostControl)typed).Name).IsEqualTo(name);
        await Assert.That(((INavigationHostControl)control).Name).IsEqualTo(name);
    }

    /// <summary>Checks each control answers to its host name through the hosting contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostContract_GivesTheHostName()
    {
        var control = new TestNavigationUserControl();
        control.InitializeForTest();

        await Assert.That(((INavigationHostControl)control).Name).IsEqualTo(control.NavigationFrame!.HostName);
    }

    /// <summary>Checks a typed control makes its view model when it is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownTypedControl_MakesItsViewModel()
    {
        AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
        var control = new NavigationUserControl<PageViewModel>();
        IViewFor view = control;
        using var host = new ControlHost(control);

        await Assert.That(control.BindingRoot).IsNotNull();
        await Assert.That(view.ViewModel).IsSameReferenceAs(control.ViewModel);
    }

    /// <summary>Checks typed controls share the one view model property of the untyped control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedControls_UseNonGenericPropertyOwner()
    {
        var first = new NavigationUserControl<PageViewModel>();
        var second = new NavigationUserControl<OtherViewModel>();
        var firstModel = new PageViewModel();
        var secondModel = new OtherViewModel();
        first.ViewModel = firstModel;
        _ = second.SetValue(NavigationUserControl.ViewModelProperty, secondModel);

        await Assert.That(NavigationUserControl.ViewModelProperty.OwnerType).IsEqualTo(typeof(NavigationUserControl));
        await Assert.That(first.GetValue(NavigationUserControl.ViewModelProperty)).IsSameReferenceAs(firstModel);
        await Assert.That(second.ViewModel).IsSameReferenceAs(secondModel);
        ((IViewFor)first).ViewModel = null;
        await Assert.That(first.ViewModel).IsNull();
        await Assert.That(second.ViewModel).IsSameReferenceAs(secondModel);
    }
}
