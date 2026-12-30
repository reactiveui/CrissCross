// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Documents;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using StackPanel = System.Windows.Controls.StackPanel;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using StackPanel = System.Windows.Controls.StackPanel;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>FontIcon</c>.</summary>
public sealed partial class FontIconPropertyTests
{
    /// <summary>How far two font sizes may differ and still be the same.</summary>
    private const double Tolerance = 0.5D;

    /// <summary>A font icon with the default size takes its parent's size, and later styling reaches its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontIcon_TakesItsParentsSizeAndFollowsItsStyle()
    {
        const double ParentSize = 30D;
        var panel = new StackPanel();
        TextElement.SetFontSize(panel, ParentSize);
        var icon = new ExposedFontIcon { FontSize = SystemFonts.MessageFontSize };
        _ = panel.Children.Add(icon);
        icon.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
        icon.FontStyle = FontStyles.Italic;
        var styled = icon.ExposedText?.FontStyle == FontStyles.Italic;
        var sized = Math.Abs(icon.FontSize - ParentSize) < Tolerance;
        icon.ExposedText = null;
        icon.FontStyle = FontStyles.Normal;
        await Assert.That(styled && sized && icon.ExposedText is null).IsTrue();
    }

    /// <summary>A font icon that shows its text block.</summary>
    private sealed class ExposedFontIcon : FontIcon
    {
        /// <summary>Gets or sets the text block.</summary>
        internal TextBlock? ExposedText
        {
            get => TextBlock;
            set => TextBlock = value;
        }
    }
}
