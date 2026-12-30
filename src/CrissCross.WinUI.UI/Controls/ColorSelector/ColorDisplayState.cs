// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Input;
using ButtonBase = Microsoft.UI.Xaml.Controls.Primitives.ButtonBase;
using CornerRadius = Microsoft.UI.Xaml.CornerRadius;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="ColorDisplay"/> that change.</summary>
internal readonly record struct ColorDisplayState
{
    /// <summary>Gets the swap button in the current template.</summary>
    internal ButtonBase? SwapButton { get; init; }

    /// <summary>Gets the hint swatch in the current template.</summary>
    internal Microsoft.UI.Xaml.Controls.Grid? Hint { get; init; }
}
