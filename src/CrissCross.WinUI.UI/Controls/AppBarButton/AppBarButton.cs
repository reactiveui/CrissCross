// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Adds icon content to a standard button.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class AppBarButton : NativeButton
{
    /// <summary>The foreground glyph color property.</summary>
    public static readonly DependencyProperty ForegroundGlyphColorProperty = DependencyProperty.Register(
        nameof(ForegroundGlyphColor),
        typeof(Brush),
        typeof(AppBarButton),
        new(null));

    /// <summary>Identifies the IconData property.</summary>
    public static readonly DependencyProperty IconDataProperty = DependencyProperty.Register(
        nameof(IconData),
        typeof(Geometry),
        typeof(AppBarButton),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="AppBarButton"/> class.</summary>
    public AppBarButton() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(AppBarButton));

    /// <summary>Gets or sets the icon path data from a list of default Icons.</summary>
    /// <value>The icon path data.</value>
    [Description("Gets/Sets the Icon value")]
    [Category("Common")]
    public AppBarIcons Icon
    {
        get => (AppBarIcons)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the icon path data.</summary>
    /// <value>The icon path data.</value>
    [Description("Gets/Sets the IconData value")]
    [Category("Common")]
    public Geometry? IconData
    {
        get
        {
            var iconData = GetValue(IconDataProperty);
            return iconData is null ? default : (Geometry)iconData;
        }
        set => SetValue(IconDataProperty, value);
    }

    /// <summary>Sets the icon.</summary>
    /// <param name="d">The d.</param>
    /// <param name="e">
    /// The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.
    /// </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetIcon(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((AppBarButton)d).IconData = AppBarIconGeometry.Create((AppBarIcons)e.NewValue);
}
