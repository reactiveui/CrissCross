// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A vertically merged cell that later rows still continue.</summary>
/// <param name="Remaining">The number of rows still to continue.</param>
/// <param name="Span">The number of columns it covers.</param>
internal readonly record struct DocxRowMerge(int Remaining, int Span);
