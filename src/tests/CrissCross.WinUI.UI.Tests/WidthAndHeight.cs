// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>StillImagePropertyTests</c> and the tests like it compare: width and height.</summary>
/// <param name="Width">The width.</param>
/// <param name="Height">The height.</param>
[System.Diagnostics.DebuggerDisplay("WidthAndHeight: {ToString(),nq}")]
internal readonly record struct WidthAndHeight(int Width, int Height);
