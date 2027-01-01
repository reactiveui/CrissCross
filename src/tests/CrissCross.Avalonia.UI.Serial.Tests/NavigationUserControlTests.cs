// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Splat;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Binding.Reactive;
using UiNavigationUserControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using ReactiveUI;
using ReactiveUI.Binding;
using UiNavigationUserControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaUiNavigationUserControlFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationUserControl</c>.</summary>
public sealed class NavigationUserControlTests
{
    /// <summary>Verifies initialization creates and registers the composed navigation frame.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnInitialized_WhenHostNameIsSet_ConfiguresNavigationFrame()
    {
        using var control = new TestNavigationUserControl { HostName = HostName, NavigateBackIsEnabled = false };

        control.InitializeForTest();

        await Assert.That(control.NavigationFrame).IsNotNull();
        await Assert.That(control.NavigationFrame!.HostName).IsEqualTo(HostName);
        await Assert.That(control.NavigationFrame.Name).IsEqualTo(HostName);
        await Assert.That(control.NavigationFrame.NavigateBackIsEnabled).IsFalse();
        await Assert.That(control.Content).IsSameReferenceAs(control.NavigationFrame);
        await Assert.That(((IUseNavigation)control).Name).IsEqualTo(HostName);
    }

    /// <summary>Verifies content supplied before initialization is preserved inside the composed frame.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnInitialized_WhenConsumerContentExists_MovesContentIntoNavigationFrame()
    {
        var consumerContent = new Button { Content = "Existing content" };
        using var control = new TestNavigationUserControl { HostName = HostName, Content = consumerContent };

        control.InitializeForTest();

        await Assert.That(control.NavigationFrame).IsNotNull();
        await Assert.That(control.Content).IsSameReferenceAs(control.NavigationFrame);
        await Assert.That(control.NavigationFrame!.Content).IsSameReferenceAs(consumerContent);
        await Assert.That(consumerContent.Parent).IsSameReferenceAs(control.NavigationFrame);
    }

    /// <summary>Checks a disposed control has no frame, and does not make another one.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DisposedControl_StaysEmpty()
    {
        var control = new TestNavigationUserControl { Name = HostName };
        control.InitializeForTest();
        var frame = control.NavigationFrame!;
        await Assert.That(frame.HostName).IsEqualTo(HostName);
        control.Dispose();
        control.Dispose();
        await Assert.That(frame.IsDisposed).IsTrue();
        control.InitializeForTest();
        await Assert.That(control.NavigationFrame).IsNull();
        await Assert.That(control.Content).IsNull();
    }

    /// <summary>Verifies default host names are unique for multiple control instances.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnInitialized_WhenTwoControlsUseDefaults_GeneratesUniqueHostNames()
    {
        using var first = new TestNavigationUserControl();
        using var second = new TestNavigationUserControl();

        first.InitializeForTest();
        second.InitializeForTest();

        await Assert.That(first.NavigationFrame).IsNotNull();
        await Assert.That(second.NavigationFrame).IsNotNull();
        await Assert.That(first.NavigationFrame!.HostName).IsNotNull();
        await Assert.That(second.NavigationFrame!.HostName).IsNotNull();
        await Assert.That(first.NavigationFrame.HostName).IsNotEqualTo(second.NavigationFrame.HostName);
        await Assert.That(first.Content).IsSameReferenceAs(first.NavigationFrame);
        await Assert.That(second.Content).IsSameReferenceAs(second.NavigationFrame);
    }

    /// <summary>Verifies content supplied after initialization is still hosted by the navigation frame.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Content_WhenSetAfterInitialization_RemainsHostedByNavigationFrame()
    {
        var consumerContent = new Button { Content = "Updated content" };
        using var control = new TestNavigationUserControl { HostName = HostName };

        control.InitializeForTest();
        control.Content = consumerContent;

        await Assert.That(control.Content).IsSameReferenceAs(control.NavigationFrame);
        await Assert.That(control.NavigationFrame!.Content).IsSameReferenceAs(consumerContent);
        await Assert.That(consumerContent.Parent).IsSameReferenceAs(control.NavigationFrame);
    }

    /// <summary>Verifies host properties update the composed frame after initialization.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HostProperties_WhenChangedAfterInitialization_UpdateNavigationFrame()
    {
        using var control = new TestNavigationUserControl { HostName = HostName };

        control.InitializeForTest();
        control.HostName = UpdatedHostName;
        control.NavigateBackIsEnabled = false;

        await Assert.That(control.NavigationFrame!.HostName).IsEqualTo(UpdatedHostName);
        await Assert.That(control.NavigationFrame.Name).IsEqualTo(HostName);
        await Assert.That(control.NavigationFrame.NavigateBackIsEnabled).IsFalse();
        await Assert.That(((IUseNavigation)control).Name).IsEqualTo(UpdatedHostName);
    }

    /// <summary>Verifies attachment and logical-host changes preserve the styled frame name.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AttachAndReattach_PreserveTheStyledFrameName()
    {
        var content = new Button { Content = "Navigation host ready" };
        using var control = new UiNavigationUserControl { HostName = HostName, Content = content };
        var window = new Window { Content = control };
        try
        {
            window.Show();
            window.UpdateLayout();
            control.HostName = UpdatedHostName;
            window.Content = null;
            window.Content = control;
            window.UpdateLayout();
            await Assert.That(control.NavigationFrame!.Name).IsEqualTo(HostName);
            await Assert.That(control.NavigationFrame.HostName).IsEqualTo(UpdatedHostName);
            await Assert.That(control.NavigationFrame.Parent).IsSameReferenceAs(control);
            await Assert.That(control.NavigationFrame.Content).IsSameReferenceAs(content);
            await Assert.That(TopLevel.GetTopLevel(content)).IsSameReferenceAs(window);
            await Assert.That(content.IsEffectivelyVisible).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Verifies the UI navigation control can navigate through the public navigation registry.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    [Test]
    public async Task NavigateToView_WhenViewLocatorResolvesViews_UpdatesComposedFrame()
    {
        using var control = new TestNavigationUserControl { HostName = HostName };

        AppLocator.CurrentMutable.RegisterConstant(new FirstViewModel());
        AppLocator.CurrentMutable.RegisterConstant(new SecondViewModel());
        control.InitializeForTest();
        control.NavigationFrame!.ViewLocator = new TestViewLocator();

        control.NavigateToView(new NavigationKeyRequest<FirstViewModel>());
        control.NavigateToView(new NavigationKeyRequest<SecondViewModel>());

        await Assert.That(control.NavigationFrame.NavigationStack.Count).IsEqualTo(ExpectedNavigationHistoryCount);
        await Assert.That(control.NavigationFrame.Content).IsTypeOf<SecondView>();
        await Assert.That(((SecondView)control.NavigationFrame.Content!).ViewModel).IsNotNull();
        await Assert.That(control.NavigationFrame.CanNavigateBack).IsTrue();
    }

    /// <summary>Verifies the typed UI control uses the non-generic XAML view-model property.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task GenericControl_UsesNonGenericViewModelProperty()
    {
        using var control = new Controls.NavigationUserControl<FirstViewModel>();
        var viewModel = new FirstViewModel();

        control.ViewModel = viewModel;

        await Assert.That(UiNavigationUserControl.ViewModelProperty.OwnerType).IsEqualTo(typeof(UiNavigationUserControl));
        await Assert.That(control.GetValue(UiNavigationUserControl.ViewModelProperty)).IsSameReferenceAs(viewModel);
        await Assert.That(((IViewFor)control).ViewModel).IsSameReferenceAs(viewModel);
        await Assert.That(control.BindingRoot).IsSameReferenceAs(viewModel);
    }

    /// <summary>Verifies disposing the wrapper disposes and clears the composed frame reference.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Dispose_WhenNavigationFrameExists_ClearsFrameReference()
    {
        var control = new TestNavigationUserControl { HostName = HostName };

        control.InitializeForTest();
        var frame = control.NavigationFrame;

        control.Dispose();

        await Assert.That(frame).IsNotNull();
        await Assert.That(control.NavigationFrame).IsNull();
    }

    /// <summary>Verifies the debugger shows a control's text, or its type name when it has no text.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DebuggerDisplay_ShowsTheTextOrTheTypeName()
    {
        using var control = new TestNavigationUserControl();
        using var generic = new Controls.NavigationUserControl<FirstViewModel>();

        await Assert.That(control.DebuggerDisplay).IsEqualTo(control.ToString());
        await Assert.That(generic.DebuggerDisplay).IsEqualTo(generic.ToString());
        await Assert.That(UiNavigationUserControl.Describe(null, typeof(TestNavigationUserControl))).IsEqualTo(nameof(TestNavigationUserControl));
    }
}
