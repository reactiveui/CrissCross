// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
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

/// <summary>Properties of the navigation frame and closing of the window.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>The frame is the one held by its property, and every close is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationFrameAndOnClosed_HoldTheFrameAndReportEveryClose()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Int[1, 3], Drawn.Of).Sample(
                static (framed, closes) =>
                {
                    ModernWindow window = new();
                    var frame = framed ? new ViewModelRoutedViewHost() : null;
                    window.SetValue(ModernWindow.NavigationFrameProperty, frame);
                    var held = ReferenceEquals(window.NavigationFrame, frame);
                    var reported = 0;
                    window.Closed += (_, _) => reported++;
                    for (var i = 0; i < closes; i++)
                    {
                        Closing(window, EventArgs.Empty);
                    }

                    return held && reported == closes;
                },
                threads: 1,
                iter: 6);
            return true;
        }
    }

    /// <summary>Calls the protected close handler.</summary>
    /// <param name="window">The window.</param>
    /// <param name="e">The event.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "OnClosed")]
    private static extern void Closing(ModernWindow window, EventArgs e);
}
