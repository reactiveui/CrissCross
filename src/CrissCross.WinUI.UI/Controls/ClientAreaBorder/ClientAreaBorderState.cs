// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="ClientAreaBorder"/> that change.</summary>
internal readonly record struct ClientAreaBorderState
{
    /// <summary>Gets the frame of the window around this border.</summary>
    internal AppWindow? Window { get; init; }

    /// <summary>Gets the value of <c>ApplicationTheme</c>.</summary>
    internal ApplicationTheme ApplicationTheme { get; init; }
}
