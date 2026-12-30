// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A change to text: a stretch of it and the characters that take its place.</summary>
/// <param name="Start">The index of the first character replaced.</param>
/// <param name="Length">The number of characters replaced.</param>
/// <param name="Text">The characters put there.</param>
internal readonly record struct TextReplacement(int Start, int Length, string Text);
