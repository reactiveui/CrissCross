// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The text between two insertion positions of a document.</summary>
/// <param name="Start">The position where it starts.</param>
/// <param name="End">The position where it ends.</param>
internal readonly record struct DocumentRange(int Start, int End);
