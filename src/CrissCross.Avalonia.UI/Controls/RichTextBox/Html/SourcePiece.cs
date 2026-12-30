// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>One piece of source that was read while looking for a character.</summary>
/// <param name="End">The index after the piece.</param>
/// <param name="IsFound">Whether the piece draws the character.</param>
internal readonly record struct SourcePiece(int End, bool IsFound);
