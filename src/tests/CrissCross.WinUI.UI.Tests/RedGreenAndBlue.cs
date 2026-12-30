// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>ColorSpaceHelperPropertyTests</c> and the tests like it compare: red, green and blue.</summary>
/// <param name="Red">The red.</param>
/// <param name="Green">The green.</param>
/// <param name="Blue">The blue.</param>
[System.Diagnostics.DebuggerDisplay("RedGreenAndBlue: {ToString(),nq}")]
internal readonly record struct RedGreenAndBlue(double Red, double Green, double Blue);
