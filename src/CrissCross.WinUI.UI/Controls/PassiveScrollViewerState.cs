// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The template parts, handlers and last metrics of a viewer.</summary>
internal readonly record struct PassiveScrollViewerState
{
    /// <summary>Gets the scroll viewer of the template.</summary>
    internal ScrollViewer? ScrollViewer { get; init; }

    /// <summary>Gets the content of the template.</summary>
    internal UIElement? ContentPart { get; init; }

    /// <summary>Gets the last reported metrics.</summary>
    internal ScrollMetrics Metrics { get; init; }

    /// <summary>Gets a value indicating whether the content used the last wheel event.</summary>
    internal bool IsWheelUsedByContent { get; init; }

    /// <summary>Gets the wheel handler of the scroll viewer.</summary>
    internal PointerEventHandler WheelHandler { get; init; }

    /// <summary>Gets the wheel handler of the content.</summary>
    internal PointerEventHandler ContentWheelHandler { get; init; }

    /// <summary>Gets the callback for the properties of the scroll viewer.</summary>
    internal DependencyPropertyChangedCallback PropertyCallback { get; init; }

    /// <summary>Gets the registrations of the property callback.</summary>
    internal long[] Tokens { get; init; }
}
