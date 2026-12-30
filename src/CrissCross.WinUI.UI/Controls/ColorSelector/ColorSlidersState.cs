// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="ColorSliders"/> that change.</summary>
internal readonly record struct ColorSlidersState
{
    /// <summary>Gets the color model tabs in the current template.</summary>
    internal SelectorBar? Selector { get; init; }
}
