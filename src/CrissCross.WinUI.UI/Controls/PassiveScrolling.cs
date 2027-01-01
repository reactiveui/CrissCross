// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The scrolling behaviour that the passive viewers share.</summary>
internal static class PassiveScrolling
{
    /// <summary>The distance of one line.</summary>
    internal const double LineStep = 16D;

    /// <summary>The properties of the scroll viewer that the viewers follow.</summary>
    private static readonly DependencyProperty[] _observedProperties =
    [
        ScrollViewer.HorizontalOffsetProperty,
        ScrollViewer.VerticalOffsetProperty,
        ScrollViewer.ViewportWidthProperty,
        ScrollViewer.ViewportHeightProperty,
        ScrollViewer.ExtentWidthProperty,
        ScrollViewer.ExtentHeightProperty,
        ScrollViewer.ComputedHorizontalScrollBarVisibilityProperty,
        ScrollViewer.ComputedVerticalScrollBarVisibilityProperty,
    ];

    /// <summary>Creates the state of a viewer with the handlers bound to it.</summary>
    /// <param name="host">The viewer.</param>
    /// <returns>The state.</returns>
    internal static PassiveScrollViewerState CreateState(IPassiveScrollHost host) => new()
    {
        WheelHandler = [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        (sender, e) => OnViewerWheel(host, (ScrollViewer)sender, e),
        ContentWheelHandler = [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        (_, e) => RecordContentWheel(host, e.Handled),
        PropertyCallback = (sender, _) => OnViewerPropertyChanged(host, (ScrollViewer)sender),
        Tokens = new long[_observedProperties.Length],
    };

    /// <summary>Remembers whether the content used a wheel event, so that the viewer leaves it alone.</summary>
    /// <param name="host">The viewer.</param>
    /// <param name="isUsed">Whether the content used the event.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void RecordContentWheel(IPassiveScrollHost host, bool isUsed) =>
        host.ScrollState = host.ScrollState with { IsWheelUsedByContent = isUsed };

    /// <summary>Takes the parts of a new template.</summary>
    /// <param name="host">The viewer.</param>
    /// <param name="scrollViewer">The scroll viewer of the template.</param>
    /// <param name="content">The content of the template.</param>
    internal static void Attach(IPassiveScrollHost host, ScrollViewer? scrollViewer, UIElement? content)
    {
        Detach(host);

        var state = host.ScrollState with { ScrollViewer = scrollViewer, ContentPart = content };
        host.ScrollState = state;
        content?.AddHandler(UIElement.PointerWheelChangedEvent, state.ContentWheelHandler, true);

        if (scrollViewer is null)
        {
            return;
        }

        for (var i = 0; i < _observedProperties.Length; i++)
        {
            state.Tokens[i] = scrollViewer.RegisterPropertyChangedCallback(_observedProperties[i], state.PropertyCallback);
        }

        scrollViewer.AddHandler(UIElement.PointerWheelChangedEvent, state.WheelHandler, true);
        Apply(host);
    }

    /// <summary>Gives the scroll viewer the settings of a viewer.</summary>
    /// <param name="host">The viewer.</param>
    internal static void Apply(IPassiveScrollHost host)
    {
        if (host.ScrollState.ScrollViewer is not { } scrollViewer)
        {
            return;
        }

        scrollViewer.VerticalScrollBarVisibility = host.VerticalScrollBarVisibility;
        scrollViewer.HorizontalScrollBarVisibility = host.HorizontalScrollBarVisibility;
        scrollViewer.VerticalScrollMode = host.VerticalScrollMode;
        scrollViewer.HorizontalScrollMode = host.HorizontalScrollMode;
        scrollViewer.IsVerticalScrollChainingEnabled = host.IsScrollSpillEnabled;
        scrollViewer.IsHorizontalScrollChainingEnabled = host.IsScrollSpillEnabled;
    }

    /// <summary>Keeps a requested offset at zero or more.</summary>
    /// <param name="offset">The requested offset, or null to keep the current one.</param>
    /// <returns>The offset to request.</returns>
    internal static double? ClampOffset(double? offset)
    {
        if (offset is not { } value)
        {
            return null;
        }

        return value > 0D ? value : 0D;
    }

    /// <summary>Decides whether the viewer keeps a wheel event from its parent, and forgets what the content did with it.</summary>
    /// <param name="host">The viewer.</param>
    /// <param name="scrollViewer">The scroll viewer that got the event.</param>
    /// <param name="isHorizontal">Whether the wheel is a horizontal one.</param>
    /// <param name="delta">How far the wheel turned.</param>
    /// <returns>Whether the event is handled, or <see langword="null"/> to leave it as it is.</returns>
    internal static bool? TakeViewerWheel(IPassiveScrollHost host, ScrollViewer scrollViewer, bool isHorizontal, int delta)
    {
        var isUsedByContent = host.ScrollState.IsWheelUsedByContent;
        host.ScrollState = host.ScrollState with { IsWheelUsedByContent = false };

        return isUsedByContent || isHorizontal
            ? null
            : !ScrollRules.PassesWheelToParent(
                scrollViewer.VerticalScrollBarVisibility == ScrollBarVisibility.Disabled,
                scrollViewer.ScrollableHeight,
                scrollViewer.VerticalOffset,
                delta,
                host.IsScrollSpillEnabled);
    }

    /// <summary>Removes the handlers from the parts of the old template.</summary>
    /// <param name="host">The viewer.</param>
    private static void Detach(IPassiveScrollHost host)
    {
        var state = host.ScrollState;
        state.ContentPart?.RemoveHandler(UIElement.PointerWheelChangedEvent, state.ContentWheelHandler);

        if (state.ScrollViewer is { } scrollViewer)
        {
            for (var i = 0; i < _observedProperties.Length; i++)
            {
                scrollViewer.UnregisterPropertyChangedCallback(_observedProperties[i], state.Tokens[i]);
            }

            scrollViewer.RemoveHandler(UIElement.PointerWheelChangedEvent, state.WheelHandler);
        }

        host.ScrollState = state with { ScrollViewer = null, ContentPart = null };
    }

    /// <summary>Reports a change of the scroll viewer.</summary>
    /// <param name="host">The viewer.</param>
    /// <param name="scrollViewer">The scroll viewer that changed.</param>
    private static void OnViewerPropertyChanged(IPassiveScrollHost host, ScrollViewer scrollViewer)
    {
        host.SetComputedScrollBarVisibility(scrollViewer.ComputedVerticalScrollBarVisibility, scrollViewer.ComputedHorizontalScrollBarVisibility);

        var current = new ScrollMetrics(
            scrollViewer.HorizontalOffset,
            scrollViewer.VerticalOffset,
            scrollViewer.ViewportWidth,
            scrollViewer.ViewportHeight,
            scrollViewer.ExtentWidth,
            scrollViewer.ExtentHeight);
        var previous = host.ScrollState.Metrics;
        if (current == previous)
        {
            return;
        }

        host.ScrollState = host.ScrollState with { Metrics = current };
        host.RaiseScrollChanged(new(previous, current));
    }

    /// <summary>Handles a wheel event of the scroll viewer.</summary>
    /// <param name="host">The viewer.</param>
    /// <param name="scrollViewer">The scroll viewer that got the event.</param>
    /// <param name="e">The event data.</param>
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    private static void OnViewerWheel(IPassiveScrollHost host, ScrollViewer scrollViewer, PointerRoutedEventArgs e)
    {
        var properties = e.GetCurrentPoint(scrollViewer).Properties;
        e.Handled = TakeViewerWheel(host, scrollViewer, properties.IsHorizontalMouseWheel, properties.MouseWheelDelta) ?? e.Handled;
    }
}
