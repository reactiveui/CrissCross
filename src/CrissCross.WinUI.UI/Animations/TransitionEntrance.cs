// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Animations;
#else
namespace CrissCross.WinUI.UI.Animations;
#endif

/// <summary>How an element moves and fades as it appears.</summary>
/// <param name="OffsetX">The horizontal distance that the element starts from.</param>
/// <param name="OffsetY">The vertical distance that the element starts from.</param>
/// <param name="Fades">Whether the element fades in.</param>
internal readonly record struct TransitionEntrance(double OffsetX, double OffsetY, bool Fades);
