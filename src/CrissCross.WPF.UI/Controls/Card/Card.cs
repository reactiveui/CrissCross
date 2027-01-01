// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays content between an optional header and footer.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(Card), "Card.bmp")]
[DebuggerDisplay("{ToString(),nq}")]
public partial class Card : System.Windows.Controls.ContentControl
{
    /// <summary>Gets or sets the content displayed below the main content. The default is no footer.</summary>
    public object Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <summary>Gets a value indicating whether the footer content is not null.</summary>
    public bool HasFooter
    {
        get => (bool)GetValue(HasFooterProperty);
    }

    /// <summary>Gets a value indicating whether the header content is not null.</summary>
    public bool HasHeader
    {
        get => (bool)GetValue(HasHeaderProperty);
    }

    /// <summary>Updates whether the card has a footer after the footer content changes.</summary>
    /// <param name="d">The card whose footer changed.</param>
    /// <param name="e">The property change. The callback reads the footer from the card.</param>
    private static void FooterChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var control = (Card)d;

        control.SetValue(HasFooterProperty, BooleanBoxes.Of(control.Footer is not null));
    }

    /// <summary>Updates whether the card has a header after the header content changes.</summary>
    /// <param name="d">The card whose header changed.</param>
    /// <param name="e">The property change. The callback reads the header from the card.</param>
    private static void HeaderChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var c = (Card)d;

        c.SetValue(HasHeaderProperty, BooleanBoxes.Of(c.Header is not null));
    }
}
