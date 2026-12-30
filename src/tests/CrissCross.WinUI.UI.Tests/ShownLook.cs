// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Reads what a shown element looks like: the elements of its template and the values its style sets.</summary>
internal static class ShownLook
{
    /// <summary>The number of levels of the template that are compared.</summary>
    private const int Depth = 4;

    /// <summary>Shows an element in a window and describes it.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The description.</returns>
    internal static async Task<string> Of(FrameworkElement element)
    {
        var look = string.Empty;
        await TestWindow.Show(element, () => look = Describe(element));
        return look;
    }

    /// <summary>Describes a shown element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The description.</returns>
    internal static string Describe(FrameworkElement element)
    {
        var text = new System.Text.StringBuilder();
        if (element is Control control)
        {
            _ = text.Append("template=").Append(control.Template is not null)
                .Append(" padding=").Append(control.Padding)
                .Append(" corner=").Append(control.CornerRadius)
                .Append(" border=").Append(control.BorderThickness)
                .Append(" minimum=").Append(control.MinWidth).Append('x').Append(control.MinHeight)
                .Append(' ');
        }

        Append(element, text, 0);
        return text.ToString();
    }

    /// <summary>Names the elements below an element.</summary>
    /// <param name="root">The element.</param>
    /// <param name="text">Receives the type and name of each element.</param>
    /// <param name="depth">The level of the element.</param>
    private static void Append(DependencyObject root, System.Text.StringBuilder text, int depth)
    {
        for (var index = 0; depth < Depth && index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            _ = text.Append('[').Append(child.GetType().Name).Append(':').Append((child as FrameworkElement)?.Name);
            Append(child, text, depth + 1);
            _ = text.Append(']');
        }
    }
}
