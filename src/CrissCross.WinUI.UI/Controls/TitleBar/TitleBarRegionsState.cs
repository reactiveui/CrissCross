// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Windows.Graphics;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="TitleBarRegions"/> that change.</summary>
internal readonly record struct TitleBarRegionsState
{
    /// <summary>Gets the areas that receive ordinary input as Windows knows them.</summary>
    internal RectInt32[] AppliedInteractive { get; init; }

    /// <summary>Gets the other areas as Windows knows them.</summary>
    internal CaptionAreas Applied { get; init; }

    /// <summary>Gets the area of the maximize button.</summary>
    internal RectInt32 Maximize { get; init; }

    /// <summary>Gets the area of the icon.</summary>
    internal RectInt32 Icon { get; init; }

    /// <summary>Gets the maximize button.</summary>
    internal TitleBarButton? MaximizeButton { get; init; }

    /// <summary>Gets the frame of the window.</summary>
    internal AppWindow? Window { get; init; }

    /// <summary>Gets the source that receives the areas and reports the pointer in them.</summary>
    internal InputNonClientPointerSource? Source { get; init; }

    /// <summary>Gets a value indicating whether the window was maximized when the maximize button went down, or null when it is not down.</summary>
    internal bool? WasMaximized { get; init; }
}
