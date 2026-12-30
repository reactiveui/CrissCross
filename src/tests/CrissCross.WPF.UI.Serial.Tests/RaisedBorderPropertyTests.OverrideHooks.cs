// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>RaisedBorder</c>.</summary>
public sealed partial class RaisedBorderPropertyTests
{
    /// <summary>Verifies the raised border draws at any size and never serializes its style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RaisedBorder_DrawsAtAnySize() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeRaised(),
            Gen.Int[0, 100],
            static (border, thickness) =>
            {
                border.BorderThickness = new(thickness);
                border.Change(Ui.RaisedBorder.BorderThicknessProperty);
                var visual = new DrawingVisual();
                using (var context = visual.RenderOpen())
                {
                    border.Draw(context);
                }

                return !border.Serializes(FrameworkElement.StyleProperty);
            })).IsTrue();

    /// <summary>A raised border.</summary>
    [DebuggerDisplay("ProbeRaised")]
    private sealed class ProbeRaised : Ui.RaisedBorder
    {
        /// <summary>Draws the border.</summary>
        /// <param name="context">The drawing context.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Draw(DrawingContext context) => OnRender(context);

        /// <summary>Asks whether a property is serialized.</summary>
        /// <param name="property">The property.</param>
        /// <returns>True when serialized.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Serializes(DependencyProperty property) => ShouldSerializeProperty(property);

        /// <summary>Reports a property change.</summary>
        /// <param name="property">The property.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Change(DependencyProperty property) =>
            OnPropertyChanged(new(property, GetValue(property), GetValue(property)));
    }
}
