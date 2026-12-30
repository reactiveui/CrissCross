// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="CommonRepeatButtonBase"/> that change.</summary>
internal readonly record struct CommonRepeatButtonBaseState
{
    /// <summary>Gets the timer that raises the repeated clicks, created on the first press.</summary>
    internal DispatcherTimer? Timer { get; init; }
}
