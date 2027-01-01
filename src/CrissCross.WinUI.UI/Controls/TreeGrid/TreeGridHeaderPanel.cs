// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Places column headers next to each other and gives those of one group the same width.</summary>
[DebuggerDisplay("{Children.Count} headers")]
public sealed partial class TreeGridHeaderPanel : Panel
{
    /// <summary>The widest width of each group, emptied and filled again by each measure pass.</summary>
    private readonly Dictionary<string, double> _widest = [with(StringComparer.Ordinal)];

    /// <summary>The values that change.</summary>
    private TreeGridHeaderPanelState _state = new() { Children = [], Widths = [], Groups = [] };

    /// <summary>Raises the width of each header to the widest one of its group.</summary>
    /// <param name="groups">The group of each header. Headers without a group keep their own width.</param>
    /// <param name="widths">The width that each header needs. It receives the shared widths.</param>
    /// <param name="widest">A dictionary with an ordinal comparer to work in. It is emptied first.</param>
    internal static void ShareWidths(ReadOnlySpan<string?> groups, Span<double> widths, Dictionary<string, double> widest)
    {
        widest.Clear();
        for (var i = 0; i < groups.Length; i++)
        {
            if (string.IsNullOrEmpty(groups[i]))
            {
                continue;
            }

            ref var width = ref CollectionsMarshal.GetValueRefOrAddDefault(widest, groups[i]!, out _);
            width = Math.Max(width, widths[i]);
        }

        for (var i = 0; i < groups.Length; i++)
        {
            if (string.IsNullOrEmpty(groups[i]))
            {
                continue;
            }

            widths[i] = widest[groups[i]!];
        }
    }

    /// <summary>Measures the headers and shares the widths inside each group.</summary>
    /// <param name="availableSize">The space for the header row.</param>
    /// <returns>The size of all headers together.</returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        var children = PanelChildren.Read(Children, _state.Children);
        var count = children.Length;
        if (count == 0)
        {
            _state = _state with { Children = children, Widths = [] };
            return default;
        }

        _state = _state.Widths.Length != count || _state.Groups.Length != count
            ? new() { Children = children, Widths = new double[count], Groups = new string?[count] }
            : _state with { Children = children };

        var widths = _state.Widths;
        var groups = _state.Groups;
        var height = 0D;
        for (var i = 0; i < count; i++)
        {
            var child = children[i];
            child.Measure(new(double.PositiveInfinity, availableSize.Height));
            var desired = child.DesiredSize;
            widths[i] = desired.Width;
            groups[i] = GetHeader(child)?.Group;
            height = Math.Max(height, desired.Height);
        }

        ShareWidths(groups, widths, _widest);
        var total = 0D;
        foreach (var width in widths)
        {
            total += width;
        }

        return new(total, height);
    }

    /// <summary>Places the headers from left to right.</summary>
    /// <param name="finalSize">The space of the header row.</param>
    /// <returns>The used size.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var left = 0D;
        var widths = _state.Widths;
        var children = PanelChildren.Current(Children, _state.Children);
        for (var i = 0; i < children.Length && i < widths.Length; i++)
        {
            children[i].Arrange(new(left, 0D, widths[i], finalSize.Height));
            left += widths[i];
        }

        return finalSize;
    }

    /// <summary>Gets the header in a child, which can be a container around it.</summary>
    /// <param name="child">The child of the panel.</param>
    /// <returns>The header, or <c>null</c> for other content.</returns>
    private static TreeGridHeader? GetHeader(UIElement child) =>
        child as TreeGridHeader ?? (child as ContentPresenter)?.Content as TreeGridHeader;
}
