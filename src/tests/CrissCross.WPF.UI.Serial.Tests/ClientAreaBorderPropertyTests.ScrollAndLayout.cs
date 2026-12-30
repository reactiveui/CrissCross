// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVE_SHIM
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.Reactive.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>ClientAreaBorder</c>.</summary>
public sealed partial class ClientAreaBorderPropertyTests
{
    /// <summary>Verifies the window border knows the frame thickness.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClientAreaBorder_AddsTheFrameAndPadding()
    {
        var border = new ProbeBorder();
        var frame = Ui.ClientAreaBorder.ResizeFrameBorderThickness;
        var padding = border.PaddedBorderThickness;
        var total = border.WindowChromeNonClientFrameThickness;

        // The border gets a visual parent when the window builds its visual tree.
        var window = new Window { Content = border };
        window.Show();
        window.Close();
        await Assert.That(DoubleComparison.AreClose(total.Left, frame.Left + padding.Left)
            && DoubleComparison.AreClose(total.Top, frame.Top + padding.Top)
            && border.Parents > 0).IsTrue();
    }

    /// <summary>A window border that counts parent changes.</summary>
    [DebuggerDisplay("ProbeBorder: {Padding}")]
    private sealed class ProbeBorder : Ui.ClientAreaBorder
    {
        /// <summary>Gets the number of parent changes.</summary>
        internal int Parents { get; private set; }

        /// <inheritdoc/>
        protected override void OnVisualParentChanged(DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);
            Parents++;
        }
    }
}
