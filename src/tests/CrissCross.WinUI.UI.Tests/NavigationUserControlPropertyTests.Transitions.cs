// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Model = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel;
using ModelControl = CrissCross.Reactive.WinUI.UI.Controls.NavigationUserControl<CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel>;
using NavigationUserControl = CrissCross.Reactive.WinUI.UI.Controls.NavigationUserControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Model = CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel;
using ModelControl = CrissCross.WinUI.UI.Controls.NavigationUserControl<CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel>;
using NavigationUserControl = CrissCross.WinUI.UI.Controls.NavigationUserControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how a navigation user control shows a new view.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>A view that slides, drops or bounces in starts away from its place.</summary>
    /// <param name="transition">The transition of the control.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(TransitionType.Move)]
    [Arguments(TransitionType.Slide)]
    [Arguments(TransitionType.Drop)]
    [Arguments(TransitionType.Bounce)]
    public async Task Transition_MovingKinds_TranslateTheNewView(TransitionType transition)
    {
        var control = new NavigationUserControl { Name = $"move-{Guid.NewGuid():N}", Transition = transition };
        var view = new Grid();
        var still = new StillView();

        await TestWindow.Show(control, async () =>
        {
            _ = await TestWindow.WaitUntil(() => control.NavigationFrame.ActualWidth > 0D && control.NavigationFrame.ActualHeight > 0D);
            control.NavigationFrame.Content = view;
            control.NavigationFrame.Content = still;
            control.NavigationFrame.Content = "not an element";
        });

        await Assert.That(view.RenderTransform is TranslateTransform).IsTrue();
        await Assert.That(still.RenderTransform is TranslateTransform).IsFalse();
    }

    /// <summary>A change of the back setting reaches a host that exists.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBackIsEnabled_ChangedAfterLoading_ReachesTheHost()
    {
        var control = new NavigationUserControl { Name = $"back-{Guid.NewGuid():N}" };
        bool? seen = null;

        await TestWindow.Show(control, () =>
        {
            control.NavigateBackIsEnabled = false;
            seen = control.NavigationFrame.NavigateBackIsEnabled;
        });

        await Assert.That(seen).IsFalse();
    }

    /// <summary>Before there is a host, and on an object that is not a navigation control, the setting is only stored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBackIsEnabled_WithoutAHost_IsOnlyStored()
    {
        var control = new NavigationUserControl();
        var other = new Grid();

        control.NavigateBackIsEnabled = false;
        other.SetValue(NavigationUserControl.NavigateBackIsEnabledProperty, false);

        await Assert.That(control.NavigateBackIsEnabled).IsFalse();
        await Assert.That(control.NavigationFrame).IsNull();
        await Assert.That((bool?)other.GetValue(NavigationUserControl.NavigateBackIsEnabledProperty)).IsFalse();
    }

    /// <summary>The generic control keeps its settings and passes them to the host it creates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericControl_PassesItsSettingsToTheHost()
    {
        var control = new ModelControl { Name = $"model-{Guid.NewGuid():N}", Transition = TransitionType.Slide, ViewModel = new() };
        var view = new Grid();
        var seen = string.Empty;

        await TestWindow.Show(control, async () =>
        {
            _ = await TestWindow.WaitUntil(() => control.NavigationFrame.ActualWidth > 0D);
            var created = control.NavigationFrame.NavigateBackIsEnabled;
            control.NavigateBackIsEnabled = false;
            List<bool?> back = [];
            using var subscription = control.CanNavigateBack.Subscribe(back.Add);
            control.NavigationFrame.Content = view;
            seen = $"{created} {control.NavigateBackIsEnabled} {control.NavigationFrame.NavigateBackIsEnabled} {control.Transition} {back.Contains(true)}";
        });

        await Assert.That(seen).IsEqualTo("True False False Slide False");
        await Assert.That(view.RenderTransform is TranslateTransform).IsTrue();
    }

    /// <summary>A view that asks to be shown without a transition.</summary>
    private sealed partial class StillView : UserControl, INavigationAnimationPreference
    {
        /// <inheritdoc/>
        public bool AnimatesNavigation => false;
    }
}
