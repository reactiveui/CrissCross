// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>How far a <see cref="NumberExpression"/> has read.</summary>
/// <param name="Position">The position of the next character.</param>
/// <param name="Depth">The current nesting depth.</param>
internal readonly record struct NumberExpressionState(int Position, int Depth);
