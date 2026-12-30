// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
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

/// <summary>Properties of the behavior the modern windows share.</summary>
public sealed class ModernWindowsPropertyTests
{
    /// <summary>The most calls reported.</summary>
    private const int MostCalls = 10;

    /// <summary>The busy state shows exactly while some call is busy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Report_IsVisibleWhileACallIsBusy() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf("a", "b", "c"), Gen.Bool, Drawn.Of).Array[1, MostCalls].Sample(static reports =>
        {
            var state = ModernWindows.NewBusy();
            var visibility = Visibility.Collapsed;
            using var visibilities = state.Visibility.Subscribe(value => visibility = value);
            HashSet<string> busy = [with(StringComparer.Ordinal)];
            foreach (var (call, isBusy) in reports)
            {
                _ = isBusy ? busy.Add(call) : busy.Remove(call);
                ModernWindows.Report(state, call, isBusy, call);
            }

            return (visibility == Visibility.Visible) == (busy.Count > 0);
        })).ThrowsNothing();

    /// <summary>However often a window is released, only the first call acts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Release_ActsOnlyOnTheFirstCall() =>
        await Assert.That(static () => Gen.Bool.Array[1, MostCalls].Sample(static calls =>
        {
            var released = 0;
            using CompositeDisposable cleanUp = [];
            var state = ModernWindows.NewBusy();
            foreach (var disposing in calls)
            {
                ModernWindows.Release(ref released, disposing, state, cleanUp);
            }

            return cleanUp.IsDisposed == calls[0] && released == 1;
        })).ThrowsNothing();
}
