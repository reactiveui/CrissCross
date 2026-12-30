// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The outer color of a converted brush, and whether converting it again kept it.</summary>
/// <param name="Color">The color of the last stop.</param>
/// <param name="Reused">Whether the gradient was kept.</param>
[System.Diagnostics.DebuggerDisplay("EdgeColorAndReuse: {ToString(),nq}")]
internal readonly record struct EdgeColorAndReuse(Color Color, bool Reused);
