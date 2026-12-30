// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>VisualStateGroupListener</c> and the helpers of visual state groups.</summary>
public sealed partial class VisualStateGroupListenerTests
{
    /// <summary>A template with two states.</summary>
    private const string Stated =
        "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">"
        + "<Grid><VisualStateManager.VisualStateGroups><VisualStateGroup x:Name=\"States\">"
        + "<VisualState x:Name=\"One\" /><VisualState x:Name=\"Two\" />"
        + "</VisualStateGroup></VisualStateManager.VisualStateGroups></Grid></ControlTemplate>";

    /// <summary>A listener follows the state of its group, and the group helpers find states and keep animations.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task VisualStates_AreFollowed()
    {
        var seen = string.Empty;
        var control = new ContentControl { Template = (ControlTemplate)XamlReader.Load(Stated) };
        await TestWindow.Show(control, async () =>
        {
            var group = VisualStateManager.GetVisualStateGroups((FrameworkElement)Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(control, 0))[0];
            var listener = new VisualStateGroupListener();
            VisualStateGroupListener.SetListener(group, listener);
            var went = VisualStateManager.GoToState(control, "One", false);
            _ = await TestWindow.WaitUntil(() => listener.CurrentStateName == "One");
            var one = $"{went} {group.CurrentState?.Name} {listener.CurrentStateName}";
            _ = VisualStateManager.GoToState(control, "Two", false);
            _ = await TestWindow.WaitUntil(() => listener.CurrentStateName == "Two");
            var two = listener.CurrentStateName;
            var same = VisualStateGroupListener.GetListener(group) == listener && listener.Group == group;
            VisualStateGroupListener.SetListener(group, null);
            _ = VisualStateManager.GoToState(control, "One", false);
            var found = group.GetState("Two")?.Name;
            var missing = group.GetState("Absent") is null;
            var first = new Microsoft.UI.Xaml.Media.Animation.Storyboard();
            var second = new Microsoft.UI.Xaml.Media.Animation.Storyboard();
            group.StartNewThenStopOld(first, null);
            group.StartNewThenStopOld(first, second);
            var kept = group.GetCurrentStoryboards().Count;
            group.StartNewThenStopOld(second);
            seen = $"{one} {two} {same} {listener.Group is null} {listener.Visibility} {found} {missing} {kept} {group.GetCurrentStoryboards().Count}";
        });

        await Assert.That(seen).IsEqualTo("True One One Two True True Collapsed Two True 2 1");
    }
}
