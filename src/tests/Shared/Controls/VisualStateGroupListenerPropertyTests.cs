// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>VisualStateGroupListener</c>.</summary>
public sealed class VisualStateGroupListenerPropertyTests
{
    /// <summary>Verifies Group reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Group_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new VisualStateGroupListener(),
            VisualStateGroupListener.GroupProperty,
            static owner => owner.Group)).IsTrue();

    /// <summary>Verifies CurrentStateName reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentStateName_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new VisualStateGroupListener(),
            VisualStateGroupListener.CurrentStateNameProperty,
            static owner => owner.CurrentStateName)).IsTrue();

    /// <summary>A listener leaves its group when the property is cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Listener_WhenCleared_LeavesItsGroup()
    {
        var group = new VisualStateGroup();
        VisualStateGroupListener.SetListener(group, new());
        group.ClearValue(VisualStateGroupListener.ListenerProperty);
        await Assert.That(VisualStateGroupListener.GetListener(group) is null).IsTrue();
    }
}
