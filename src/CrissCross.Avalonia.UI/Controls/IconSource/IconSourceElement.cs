// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents an icon that uses an IconSource as its content.</summary>
[System.Diagnostics.DebuggerDisplay("IconSourceElement: {IconSource}")]
public class IconSourceElement : Control, IIconElement
{
    /// <summary>Property for <see cref="Foreground"/>, which is shared with text elements.</summary>
    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<IconSourceElement>();

    /// <summary>Property for <see cref="IconSource"/>.</summary>
    public static readonly StyledProperty<IconSource?> IconSourceProperty = AvaloniaProperty.Register<
        IconSourceElement,
        IconSource?
    >(nameof(IconSource));

    /// <summary>Initializes static members of the <see cref="IconSourceElement"/> class. It stops icons from taking keyboard focus.</summary>
    static IconSourceElement() => FocusableProperty.OverrideDefaultValue<IconSourceElement>(false);

    /// <summary>Gets or sets the brush used to draw the icon.</summary>
    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>Gets or sets the IconSource.</summary>
    public IconSource? IconSource
    {
        get => GetValue(IconSourceProperty);
        set => SetValue(IconSourceProperty, value);
    }

    /// <summary>Creates the icon element.</summary>
    /// <returns>The icon, or null when there is no source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IIconElement? CreateIconElement() => IconSource?.CreateIconElement();
}
