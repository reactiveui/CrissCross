// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Documents;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The behavior the icon elements share.</summary>
internal static class IconElements
{
    /// <summary>The metadata of an icon's foreground, which children inherit.</summary>
    /// <param name="changed">Called when the foreground changes.</param>
    /// <returns>New metadata.</returns>
    internal static FrameworkPropertyMetadata ForegroundMetadata(PropertyChangedCallback changed) =>
        new(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits, changed);

    /// <summary>Takes an icon type out of focus and tab order.</summary>
    /// <param name="type">The icon type.</param>
    internal static void RemoveFromTabOrder(Type type)
    {
        UIElement.FocusableProperty.OverrideMetadata(type, new FrameworkPropertyMetadata(false));
        KeyboardNavigation.IsTabStopProperty.OverrideMetadata(type, new FrameworkPropertyMetadata(false));
    }

    /// <summary>Makes the single child that holds what an icon draws.</summary>
    /// <param name="child">What the icon draws.</param>
    /// <returns>The layout root.</returns>
    internal static Grid CreateLayoutRoot(UIElement child)
    {
        Grid root = new() { Background = Brushes.Transparent, SnapsToDevicePixels = true };
        _ = root.Children.Add(child);
        return root;
    }

    /// <summary>Rejects any visual child index but the first.</summary>
    /// <param name="index">The index.</param>
    /// <exception cref="ArgumentOutOfRangeException">The index is not zero.</exception>
    internal static void RequireFirstChild(int index)
    {
        if (index == 0)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(index), "An icon has only 1 child");
    }

    /// <summary>Measures an icon by its layout root.</summary>
    /// <param name="root">The layout root.</param>
    /// <param name="availableSize">The space offered.</param>
    /// <returns>The size wanted.</returns>
    internal static Size Measure(UIElement root, Size availableSize)
    {
        root.Measure(availableSize);
        return root.DesiredSize;
    }

    /// <summary>Gives the layout root all of an icon's space.</summary>
    /// <param name="root">The layout root.</param>
    /// <param name="finalSize">The space.</param>
    /// <returns>The space used.</returns>
    internal static Size Arrange(UIElement root, Size finalSize)
    {
        root.Arrange(new(default, finalSize));
        return finalSize;
    }

    /// <summary>Turns an icon source element into its icon, and rejects anything that is not an icon.</summary>
    /// <param name="o">The object whose property is set.</param>
    /// <param name="baseValue">The value set.</param>
    /// <returns>The icon, or <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException">The value is not an icon.</exception>
    internal static object? Coerce(DependencyObject o, object? baseValue)
    {
        _ = o;
        return baseValue switch
        {
            IconSourceElement iconSourceElement => iconSourceElement.CreateIconElement(),
            IIconElement or null => baseValue,
            _ => throw new ArgumentException(
                message: $"Expected either '{typeof(IconSourceElement)}' or '{typeof(IIconElement)}' but got '{baseValue.GetType()}'.",
                paramName: nameof(baseValue)),
        };
    }
}
