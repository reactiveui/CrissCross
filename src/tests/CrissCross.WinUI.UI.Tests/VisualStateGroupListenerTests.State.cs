// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the state name that <c>VisualStateGroupListener</c> reports.</summary>
public sealed partial class VisualStateGroupListenerTests
{
    /// <summary>A listener reports the state that its group is already in, and nothing for a change to no state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Group_InAState_IsReportedAtOnce()
    {
        var control = new ContentControl { Template = (ControlTemplate)XamlReader.Load(Stated) };
        string? atOnce = null;
        var afterNoState = (string?)"unset";
        await TestWindow.Show(control, () =>
        {
            var group = VisualStateManager.GetVisualStateGroups((FrameworkElement)VisualTreeHelper.GetChild(control, 0))[0];
            _ = VisualStateManager.GoToState(control, "Two", false);
            var listener = new VisualStateGroupListener { Group = group };
            atOnce = listener.CurrentStateName;

            listener.OnCurrentStateChanged(group, new());
            afterNoState = listener.CurrentStateName;
        });

        await Assert.That(atOnce).IsEqualTo("Two");
        await Assert.That(afterNoState).IsNull();
    }
}
