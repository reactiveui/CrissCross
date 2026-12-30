// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>How far a group of items has been scrolled.</summary>
/// <param name="RowIndex">The row at that distance.</param>
/// <param name="Pixels">The distance into the group.</param>
internal readonly record struct GroupOffset(int RowIndex, double Pixels);
