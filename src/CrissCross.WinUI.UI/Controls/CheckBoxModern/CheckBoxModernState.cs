// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="CheckBoxModern"/> that change.</summary>
internal readonly record struct CheckBoxModernState
{
    /// <summary>Gets the label font size so it can be restored when automatic sizing is turned off.</summary>
    internal double LastFontSize { get; init; }

    /// <summary>Gets the timer that waits before the disabled state changes the check.</summary>
    internal DispatcherTimer? DisabledTimer { get; init; }

    /// <summary>Gets a value indicating whether the pointer is over the control.</summary>
    internal bool IsPointerOver { get; init; }

    /// <summary>Gets a value indicating whether the control is in the visual tree and tracks its command.</summary>
    internal bool IsLoaded { get; init; }
}
