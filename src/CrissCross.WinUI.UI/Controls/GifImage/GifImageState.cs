// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using NativeImage = Microsoft.UI.Xaml.Controls.Image;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="GifImage"/> that change.</summary>
internal readonly record struct GifImageState
{
    /// <summary>Gets the template image that shows the animation.</summary>
    internal NativeImage? Image { get; init; }
}
