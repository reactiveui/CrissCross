// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What a move selected, without and with a drag.</summary>
/// <param name="Ignored">Whether the move without a drag was used.</param>
/// <param name="X">The horizontal value after it.</param>
/// <param name="Y">The vertical value after it.</param>
/// <param name="Used">Whether the move with a drag was used.</param>
/// <param name="HeadX">The horizontal head after the drag.</param>
/// <param name="HeadY">The vertical head after the drag.</param>
[System.Diagnostics.DebuggerDisplay("DragSelection: {ToString(),nq}")]
internal readonly record struct DragSelection(bool Ignored, double X, double Y, bool Used, double HeadX, double HeadY);
