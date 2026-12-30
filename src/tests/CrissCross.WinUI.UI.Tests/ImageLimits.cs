// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The limits an image is loaded under.</summary>
/// <param name="Bytes">The most bytes.</param>
/// <param name="Pixels">The most pixels.</param>
[System.Diagnostics.DebuggerDisplay("ImageLimits: {ToString(),nq}")]
internal readonly record struct ImageLimits(int Bytes, int Pixels);
