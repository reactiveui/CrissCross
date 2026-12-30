// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>What every icon element with one child does when it is measured, arranged and asked for its child.</summary>
internal static class IconContract
{
    /// <summary>Checks the single child, and the sizes of a measure and an arrange.</summary>
    /// <param name="members">The icon's protected members.</param>
    /// <param name="available">The space offered.</param>
    /// <returns>Whether the icon has one stable child, fits the space and fills what it is given.</returns>
    internal static bool Behaves(IconMembers members, Size available)
    {
        var child = members.Child(0);
        var measured = members.Measure(available);
        return members.ChildCount() == 1
            && ReferenceEquals(child, members.Child(0))
            && Refuses(members, 1)
            && measured.Width <= available.Width
            && measured.Height <= available.Height
            && members.Arrange(available) == available;
    }

    /// <summary>Checks that a child index past the first is refused.</summary>
    /// <param name="members">The icon's protected members.</param>
    /// <param name="index">The index.</param>
    /// <returns>Whether it was refused.</returns>
    private static bool Refuses(IconMembers members, int index)
    {
        try
        {
            _ = members.Child(index);
            return false;
        }
        catch (ArgumentOutOfRangeException)
        {
            return true;
        }
    }

    /// <summary>The protected members of one icon.</summary>
    /// <param name="ChildCount">Gets the number of visual children.</param>
    /// <param name="Child">Gets a visual child.</param>
    /// <param name="Measure">Measures the icon.</param>
    /// <param name="Arrange">Arranges the icon.</param>
    internal sealed record IconMembers(Func<int> ChildCount, Func<int, Visual> Child, Func<Size, Size> Measure, Func<Size, Size> Arrange);
}
