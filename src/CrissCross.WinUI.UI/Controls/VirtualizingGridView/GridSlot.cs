// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The cell of a grid item and the space around the cells.</summary>
/// <param name="Slot">The width of a cell.</param>
/// <param name="Margin">The space at the sides of the grid.</param>
internal readonly record struct GridSlot(double Slot, double Margin);
