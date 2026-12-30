// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Hardware;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Hardware;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the contract of <c>IDpiAwareControl</c>.</summary>
public sealed class IDpiAwareControlPropertyTests
{
    /// <summary>Verifies a control reports the display scale it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentWindowDisplayDpi_ReportsTheScale()
    {
        var scale = Gen.Double[0.5, 4];
        Gen.Select(scale, scale, Drawn.Of).Sample(static (x, y) =>
        {
            var control = new Scaled(new(x, y));
            return DoubleComparison.AreClose(control.CurrentWindowDisplayDpi.DpiScaleX, x)
                && DoubleComparison.AreClose(control.CurrentWindowDisplayDpi.DpiScaleY, y);
        });
        await Task.CompletedTask;
    }

    /// <summary>A control on a display.</summary>
    /// <param name="dpi">The display's density.</param>
    [DebuggerDisplay("Scaled: {CurrentWindowDisplayDpi}")]
    private sealed class Scaled(DisplayDpi dpi) : IDpiAwareControl
    {
        /// <inheritdoc/>
        public DisplayDpi CurrentWindowDisplayDpi => dpi;
    }
}
