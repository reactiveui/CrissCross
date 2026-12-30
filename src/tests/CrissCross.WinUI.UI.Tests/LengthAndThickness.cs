// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>WrapLayoutTests</c> and the tests like it compare: length and thickness.</summary>
/// <param name="Length">The length.</param>
/// <param name="Thickness">The thickness.</param>
[System.Diagnostics.DebuggerDisplay("LengthAndThickness: {ToString(),nq}")]
internal readonly record struct LengthAndThickness(double Length, double Thickness);
