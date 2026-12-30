// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>ScrollingFollowsAModelOfTheOffsets</c> and the tests like it compare: x, y and reported.</summary>
/// <param name="X">The x.</param>
/// <param name="Y">The y.</param>
/// <param name="Reported">The reported.</param>
[System.Diagnostics.DebuggerDisplay("XYAndReported: {ToString(),nq}")]
internal readonly record struct XYAndReported(double X, double Y, int Reported);
