// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="BusyOverlay"/> that change.</summary>
internal readonly record struct BusyOverlayState
{
    /// <summary>Gets the ring that shows the progress.</summary>
    internal ProgressRing? Ring { get; init; }
}
