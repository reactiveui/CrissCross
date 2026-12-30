// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws an icon using text from the selected font. The text supplies the icon shape, or glyph.</summary>
[System.ComponentModel.ToolboxItem(true)]
[System.Drawing.ToolboxBitmap(typeof(FontIcon), "FontIcon.bmp")]
[DebuggerDisplay("{ToString(),nq}")]
public partial class FontIcon : FrameworkElement, IFontIconHost
{
    /// <summary>Property for <see cref="Foreground"/>.</summary>
    public static readonly DependencyProperty ForegroundProperty = System.Windows.Documents.TextElement.ForegroundProperty.AddOwner(
        typeof(FontIcon),
        IconElements.ForegroundMetadata(static (d, args) => ((FontIcon)d).OnForegroundChanged(args)));

    /// <summary>Property for <see cref="FontFamily"/>.</summary>
    public static readonly DependencyProperty FontFamilyProperty = DependencyProperty.Register(
        nameof(FontFamily),
        typeof(FontFamily),
        typeof(FontIcon),
        FontIcons.FontFamilyMetadata());

    /// <summary>Property for <see cref="FontSize"/>.</summary>
    public static readonly DependencyProperty FontSizeProperty = System.Windows.Documents.TextElement.FontSizeProperty.AddOwner(
        typeof(FontIcon),
        FontIcons.FontSizeMetadata());

    /// <summary>Property for <see cref="FontStyle"/>.</summary>
    public static readonly DependencyProperty FontStyleProperty = DependencyProperty.Register(
        nameof(FontStyle),
        typeof(FontStyle),
        typeof(FontIcon),
        FontIcons.FontStyleMetadata());

    /// <summary>Property for <see cref="FontWeight"/>.</summary>
    public static readonly DependencyProperty FontWeightProperty = DependencyProperty.Register(
        nameof(FontWeight),
        typeof(FontWeight),
        typeof(FontIcon),
        FontIcons.FontWeightMetadata());

    /// <summary>Property for <see cref="Glyph"/>.</summary>
    public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(
        nameof(Glyph),
        typeof(string),
        typeof(FontIcon),
        FontIcons.GlyphMetadata());

    /// <summary>The values that change while the instance is in use.</summary>
    private FontIconState _state;

    /// <summary>The single child of the icon.</summary>
    private IconElementState _layout;

    /// <summary>Initializes static members of the <see cref="FontIcon"/> class.</summary>
    static FontIcon() => IconElements.RemoveFromTabOrder(typeof(FontIcon));

    /// <summary>Creates the single child the first time it is needed.</summary>
    /// <returns>The layout root.</returns>
    private Grid EnsureLayoutRoot()
    {
        if (_layout.LayoutRoot is { } existing)
        {
            return existing;
        }

        var root = IconElements.CreateLayoutRoot(InitializeChildren());
        _layout = _layout with { LayoutRoot = root };
        AddVisualChild(root);
        return root;
    }
}
