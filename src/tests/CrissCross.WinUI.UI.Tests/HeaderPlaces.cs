// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Where two headers were placed.</summary>
/// <param name="FirstX">The left of the first header.</param>
/// <param name="SecondX">The left of the second header.</param>
[System.Diagnostics.DebuggerDisplay("HeaderPlaces: {ToString(),nq}")]
internal readonly record struct HeaderPlaces(double FirstX, double SecondX);
