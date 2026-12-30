// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A toggle button with a chevron size for expanders and tree items.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class ToggleButton : Microsoft.UI.Xaml.Controls.Primitives.ToggleButton
{
    /// <summary>Property for <see cref="ChevronSize"/>.</summary>
    public static readonly DependencyProperty ChevronSizeProperty = DependencyProperty.Register(
        nameof(ChevronSize),
        typeof(double),
        typeof(ToggleButton),
        new(10D));

    /// <summary>Initializes a new instance of the <see cref="ToggleButton"/> class.</summary>
    public ToggleButton() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(ToggleButton));

    /// <summary>Gets or sets the size of the TreeView item chevron.</summary>
    /// <value>The font size of the chevron. The default is 10.</value>
    public double ChevronSize
    {
        get => (double)GetValue(ChevronSizeProperty);
        set => SetValue(ChevronSizeProperty, value);
    }
}
