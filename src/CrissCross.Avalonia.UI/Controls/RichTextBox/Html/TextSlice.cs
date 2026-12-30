// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A stretch of a string.</summary>
/// <param name="Start">The index of its first character.</param>
/// <param name="Length">The number of characters.</param>
internal readonly record struct TextSlice(int Start, int Length);
