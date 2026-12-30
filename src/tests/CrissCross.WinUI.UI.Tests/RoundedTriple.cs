// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Three rounded components of a color.</summary>
/// <param name="First">The first component.</param>
/// <param name="Second">The second component.</param>
/// <param name="Third">The third component.</param>
[System.Diagnostics.DebuggerDisplay("RoundedTriple: {ToString(),nq}")]
internal readonly record struct RoundedTriple(double First, double Second, double Third);
