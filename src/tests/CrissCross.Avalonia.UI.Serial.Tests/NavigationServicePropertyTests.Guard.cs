// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Library = CrissCross.Reactive.Avalonia.UI.NavigationService;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using Library = CrissCross.Avalonia.UI.NavigationService;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationService</c>.</summary>
public sealed partial class NavigationServicePropertyTests
{
    /// <summary>Checks the guard throws only until a navigation control is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ThrowIfNavigationControlIsNull_ThrowsOnlyWithoutAControl() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static set =>
            {
                ProbeService service = new();
                if (set)
                {
                    service.SetNavigationControl(new NavigationView());
                }

                try
                {
                    service.Check();
                    return set;
                }
                catch (ArgumentNullException)
                {
                    return !set;
                }
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A service which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbeService")]
    private sealed class ProbeService() : Library(new NoServices())
    {
        /// <summary>Runs the guard.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Check() => ThrowIfNavigationControlIsNull();
    }
}
