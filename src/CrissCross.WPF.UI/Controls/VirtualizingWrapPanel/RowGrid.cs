// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Items laid out in rows of equal length.</summary>
/// <param name="RowHeight">The length of one row along the scroll axis.</param>
/// <param name="ItemsPerRow">The number of items in a row.</param>
/// <param name="Count">The number of items.</param>
internal readonly record struct RowGrid(double RowHeight, int ItemsPerRow, int Count);
