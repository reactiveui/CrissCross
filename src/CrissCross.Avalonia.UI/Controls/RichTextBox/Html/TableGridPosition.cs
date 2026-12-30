// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A position in the grid of a table.</summary>
/// <param name="Row">The zero-based row.</param>
/// <param name="Column">The zero-based column.</param>
internal readonly record struct TableGridPosition(int Row, int Column);
