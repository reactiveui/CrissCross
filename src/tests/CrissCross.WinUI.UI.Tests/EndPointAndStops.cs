// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Foundation;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Where a masked gradient ends and what its stops are.</summary>
/// <param name="EndPoint">The end of the gradient.</param>
/// <param name="Stops">The stops, written as text.</param>
[System.Diagnostics.DebuggerDisplay("EndPointAndStops: {ToString(),nq}")]
internal readonly record struct EndPointAndStops(Point EndPoint, string Stops);
