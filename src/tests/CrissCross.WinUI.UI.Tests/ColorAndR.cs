// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Windows.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Windows.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>SelectedColorFollowsTheChannels</c> and the tests like it compare: color and r.</summary>
/// <param name="Color">The color.</param>
/// <param name="R">The r.</param>
[System.Diagnostics.DebuggerDisplay("ColorAndR: {ToString(),nq}")]
internal readonly record struct ColorAndR(Color Color, double R);
