// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Where a physical RTF table cell sits in its row, which is how a vertical merge finds the cell above it.</summary>
/// <param name="Left">The left boundary in twips.</param>
/// <param name="Right">The right boundary in twips, before any horizontal merge.</param>
internal readonly record struct RtfCellBoundaries(int Left, int Right);
