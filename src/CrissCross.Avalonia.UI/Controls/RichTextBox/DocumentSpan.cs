// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A run of characters in a document.</summary>
/// <param name="Start">The zero-based position of the first character.</param>
/// <param name="Length">The number of characters.</param>
[System.Diagnostics.DebuggerDisplay("DocumentSpan: {Start} + {Length}")]
public readonly record struct DocumentSpan(int Start, int Length);
