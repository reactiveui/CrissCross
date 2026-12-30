// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="WindowFrame"/> that change.</summary>
internal readonly record struct WindowFrameState
{
    /// <summary>Gets the smallest width in effective pixels.</summary>
    internal double MinWidth { get; init; }

    /// <summary>Gets the smallest height in effective pixels.</summary>
    internal double MinHeight { get; init; }

    /// <summary>Gets the display scale used for the smallest size.</summary>
    internal double Scale { get; init; }

    /// <summary>Gets the root whose display scale is followed.</summary>
    internal XamlRoot? Root { get; init; }

    /// <summary>Gets a value indicating whether the window is destroyed.</summary>
    internal bool IsClosed { get; init; }
}
