// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>TitleBarState</c>.</summary>
public sealed class TitleBarStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<TitleBarState>[] Members =
    [
        StateChanges.Member(
            static (TitleBarState state, System.Windows.Window value) => state with { CurrentWindow = value },
            static state => state.CurrentWindow,
            StateValues.Instances<System.Windows.Window>()),
        StateChanges.Member(
            static (TitleBarState state, System.Windows.Window? value) => state with { ListenedWindow = value },
            static state => state.ListenedWindow,
            StateValues.OrNull(StateValues.Instances<System.Windows.Window>())),
        StateChanges.Member(
            static (TitleBarState state, HwndSource? value) => state with { WindowSource = value },
            static state => state.WindowSource,
            StateValues.OrNull(StateValues.Instances<HwndSource>())),
        StateChanges.Member(
            static (TitleBarState state, HwndSourceHook? value) => state with { WindowHook = value },
            static state => state.WindowHook,
            StateValues.OrNull<HwndSourceHook>(
                [static (IntPtr _, int _, IntPtr _, IntPtr _, ref bool _) => IntPtr.Zero, static (IntPtr _, int _, IntPtr _, IntPtr _, ref bool _) => IntPtr.Zero])),
        StateChanges.Member(
            static (TitleBarState state, ContentPresenter? value) => state with { Icon = value },
            static state => state.Icon,
            StateValues.OrNull(StateValues.Instances<ContentPresenter>())),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(TitleBarState), Members)).ThrowsNothing();
}
