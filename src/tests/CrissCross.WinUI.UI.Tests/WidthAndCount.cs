// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>TrackWithoutSavedValuesUsesTheDefaults</c> and the tests like it compare: width and count.</summary>
/// <param name="Width">The width.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("WidthAndCount: {ToString(),nq}")]
internal readonly record struct WidthAndCount(double Width, int Count);
