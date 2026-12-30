// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The four channels of a color.</summary>
/// <param name="Alpha">The alpha channel.</param>
/// <param name="Red">The red channel.</param>
/// <param name="Green">The green channel.</param>
/// <param name="Blue">The blue channel.</param>
[System.Diagnostics.DebuggerDisplay("ArgbChannels: {ToString(),nq}")]
internal readonly record struct ArgbChannels(double Alpha, double Red, double Green, double Blue);
