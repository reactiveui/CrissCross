// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Places the items of a <see cref="StatusBar"/> in one row.</summary>
[System.Diagnostics.DebuggerDisplay("StatusBarPanel: {_state.Widths}")]
public sealed partial class StatusBarPanel : Panel
{
    /// <summary>The values that change.</summary>
    private StatusBarPanelState _state = new() { Children = [], Widths = [], AtEnd = [], Slots = [] };

    /// <summary>Gets the horizontal place of each item.</summary>
    /// <param name="widths">The width that each item needs.</param>
    /// <param name="atEnd">Whether each item stands at the right end.</param>
    /// <param name="available">The width of the row.</param>
    /// <param name="slots">Receives the start and the length of each item.</param>
    /// <remarks>End items keep their order, so the last one touches the right edge. The last start item fills the space between.</remarks>
    internal static void Arrange(ReadOnlySpan<double> widths, ReadOnlySpan<bool> atEnd, double available, Span<PanelSlot> slots)
    {
        var end = available;
        var lastStart = -1;
        for (var index = widths.Length - 1; index >= 0; index--)
        {
            if (!atEnd[index])
            {
                lastStart = Math.Max(lastStart, index);
                continue;
            }

            var length = Math.Min(widths[index], end);
            end -= length;
            slots[index] = new(end, length);
        }

        var position = 0D;
        for (var index = 0; index <= lastStart; index++)
        {
            if (atEnd[index])
            {
                continue;
            }

            var free = Math.Max(0D, end - position);
            var length = index == lastStart ? free : Math.Min(widths[index], free);
            slots[index] = new(position, length);
            position += length;
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = 0D;
        var height = 0D;
        var children = PanelChildren.Read(Children, _state.Children);
        _state = _state with { Children = children };
        foreach (var child in children)
        {
            child.Measure(new(Math.Max(0D, availableSize.Width - width), availableSize.Height));
            var desired = child.DesiredSize;
            width += desired.Width;
            height = Math.Max(height, desired.Height);
        }

        return new(width, height);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var children = PanelChildren.Current(Children, _state.Children);
        if (_state.Widths.Length != children.Length)
        {
            _state = _state with { Widths = new double[children.Length], AtEnd = new bool[children.Length], Slots = new PanelSlot[children.Length] };
        }

        for (var index = 0; index < children.Length; index++)
        {
            _state.Widths[index] = children[index].DesiredSize.Width;

            // Every element of WinUI that a panel holds is a framework element.
            _state.AtEnd[index] = IsAtEnd((FrameworkElement)children[index]);
        }

        Arrange(_state.Widths, _state.AtEnd, finalSize.Width, _state.Slots);
        for (var index = 0; index < children.Length; index++)
        {
            children[index].Arrange(new(_state.Slots[index].Start, 0D, _state.Slots[index].Length, finalSize.Height));
        }

        return finalSize;
    }

    /// <summary>Checks whether a child stands at the right end.</summary>
    /// <param name="child">The child.</param>
    /// <returns><see langword="true"/> for a child, or a container of content, with a right alignment.</returns>
    private static bool IsAtEnd(FrameworkElement child) => child.HorizontalAlignment == HorizontalAlignment.Right
        || child is ContentControl { Content: FrameworkElement { HorizontalAlignment: HorizontalAlignment.Right } };
}
