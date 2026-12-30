// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>RaisedBorder</c>.</summary>
public sealed partial class RaisedBorderPropertyTests
{
    /// <summary>A raised border does not save its style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShouldSerializeProperty_LeavesOutTheStyle()
    {
        var border = new ExposedRaisedBorder();
        await Assert.That(!border.Serializes(FrameworkElement.StyleProperty) && !border.Serializes(FrameworkElement.TagProperty)).IsTrue();
    }

    /// <summary>A template whose main border is a plain WPF border gets its padding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnRender_PadsAPlainMainBorder()
    {
        const double Edge = 2D;
        const double Inner = 3D;
        const double Side = 50D;
        var main = new FrameworkElementFactory(typeof(System.Windows.Controls.Border), "PART_MainBorder");
        var raised = new RaisedBorder { Template = new(typeof(RaisedBorder)) { VisualTree = main }, BorderThickness = new(Edge), Padding = new(Inner) };
        raised.Measure(new(Side, Side));
        raised.Arrange(new(0, 0, Side, Side));
        var part = (System.Windows.Controls.Border)raised.Template.FindName("PART_MainBorder", raised);
        await Assert.That((int)part.Padding.Left >= (int)(Edge + Inner)).IsTrue();
    }

    /// <summary>Shows what a raised border saves.</summary>
    private sealed class ExposedRaisedBorder : RaisedBorder
    {
        /// <summary>Asks whether a property is saved.</summary>
        /// <param name="property">The property.</param>
        /// <returns>Whether it is saved.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Serializes(DependencyProperty property) => ShouldSerializeProperty(property);
    }
}
