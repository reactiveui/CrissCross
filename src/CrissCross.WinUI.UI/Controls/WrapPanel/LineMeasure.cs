// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>One line of a wrapped layout.</summary>
/// <param name="End">The index after the last child of the line.</param>
/// <param name="Length">The length of the line.</param>
/// <param name="Thickness">The thickness of the line.</param>
internal readonly record struct LineMeasure(int End, double Length, double Thickness);
