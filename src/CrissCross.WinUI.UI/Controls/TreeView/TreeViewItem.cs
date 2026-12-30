// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows an optional icon beside the content of a tree item.</summary>
[DebuggerDisplay("{Content?.ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class TreeViewItem : Microsoft.UI.Xaml.Controls.TreeViewItem
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(TreeViewItem),
        new(null, static (d, e) => ((TreeViewItem)d).IconVisibility = e.NewValue is null ? Visibility.Collapsed : Visibility.Visible));

    /// <summary>Identifies the dependency property that controls whether the icon is shown.</summary>
    /// <remarks>Styles, templates, and code can set this property. The default collapses the icon.</remarks>
    public static readonly DependencyProperty IconVisibilityProperty = DependencyProperty.Register(
        nameof(IconVisibility),
        typeof(Visibility),
        typeof(TreeViewItem),
        new(Visibility.Collapsed));

    /// <summary>Initializes a new instance of the <see cref="TreeViewItem"/> class.</summary>
    public TreeViewItem()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(TreeViewItem));

        if (DerivedControlStyles.IsSubclass(GetType(), typeof(TreeViewItem)))
        {
            Loading += static (sender, _) => DerivedControlStyles.Apply(sender, typeof(TreeViewItem));
        }
    }

    /// <summary>Gets or sets the icon shown beside this item. Null collapses the icon.</summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the visibility of the icon. A new <see cref="Icon"/> also sets it.</summary>
    public Visibility IconVisibility
    {
        get => (Visibility)GetValue(IconVisibilityProperty);
        set => SetValue(IconVisibilityProperty, value);
    }
}
