// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A class to derive your own icons from. Icons cannot take keyboard focus by default.</summary>
[System.Diagnostics.DebuggerDisplay("IconElement: {Foreground}")]
public class IconElement : Control, IIconElement
{
    /// <summary>Identifies the <see cref="Foreground"/> styled property, which is shared with text elements.</summary>
    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<IconElement>();

    /// <summary>Initializes static members of the <see cref="IconElement"/> class. It stops icons from taking keyboard focus by default.</summary>
    static IconElement() => FocusableProperty.OverrideDefaultValue<IconElement>(false);

    /// <summary>Gets or sets the brush used to draw the icon.</summary>
    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>Coerces, or converts, a value assigned to an icon property into an <see cref="IIconElement"/>.</summary>
    /// <param name="o">The object that owns the property. The method does not use it.</param>
    /// <param name="baseValue">The assigned value. It must be an <see cref="IIconElement"/>, an <see cref="IconSourceElement"/> or null.</param>
    /// <returns>The icon itself, a new icon created from the icon source element, or null.</returns>
    /// <exception cref="ArgumentException"><paramref name="baseValue"/> is of any other type.</exception>
    public static object? Coerce(AvaloniaObject o, object? baseValue) =>
        baseValue switch
        {
            IconSourceElement iconSourceElement => iconSourceElement.CreateIconElement(),
            IIconElement or null => baseValue,
            _ => throw new ArgumentException(
                message: $"Expected either '{typeof(IconSourceElement)}' or '{typeof(IIconElement)}' "
                    + $"but got '{baseValue.GetType()}'.",
                paramName: nameof(baseValue)),
        };
}
