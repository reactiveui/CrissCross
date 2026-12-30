// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>Moves</c> and the tests like it compare: horizontal offset and vertical offset.</summary>
/// <param name="HorizontalOffset">The horizontal offset.</param>
/// <param name="VerticalOffset">The vertical offset.</param>
[System.Diagnostics.DebuggerDisplay("HorizontalOffsetAndVerticalOffset: {ToString(),nq}")]
internal readonly record struct HorizontalOffsetAndVerticalOffset(double HorizontalOffset, double VerticalOffset);
