// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays a CrissCross icon alongside a WPF menu item.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class MenuItem : System.Windows.Controls.MenuItem
{
    /// <summary>Initializes static members of the <see cref="MenuItem"/> class.</summary>
    static MenuItem() => IconProperty.OverrideMetadata(typeof(MenuItem), new FrameworkPropertyMetadata(null));

    /// <summary>Gets or sets the icon shown beside the item. No icon is assigned by default.</summary>
    public new IIconElement Icon
    {
        get => (IIconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }
}
