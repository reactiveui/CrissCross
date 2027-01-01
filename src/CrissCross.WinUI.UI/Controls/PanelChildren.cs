// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Reads the children of a panel for a layout pass.</summary>
/// <remarks>
/// Each call into the child collection of WinUI makes objects, so a panel reads its children once when it is measured,
/// and arranges the same array.
/// </remarks>
internal static class PanelChildren
{
    /// <summary>Copies the children of a panel.</summary>
    /// <param name="children">The children.</param>
    /// <param name="kept">The array of the last pass. It is filled again when it still has the right length.</param>
    /// <returns>The children in order.</returns>
    internal static UIElement[] Read(UIElementCollection children, UIElement[] kept)
    {
        var count = children.Count;
        if (count == 0)
        {
            return [];
        }

        var elements = kept.Length == count ? kept : new UIElement[count];
        var index = 0;
        foreach (var child in children)
        {
            elements[index] = child;
            index++;
        }

        return elements;
    }

    /// <summary>Gets the children that were read by the measure pass, or reads them when there are more or fewer now.</summary>
    /// <param name="children">The children.</param>
    /// <param name="kept">The array of the measure pass.</param>
    /// <returns>The children in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static UIElement[] Current(UIElementCollection children, UIElement[] kept) =>
        children.Count == kept.Length ? kept : Read(children, kept);
}
