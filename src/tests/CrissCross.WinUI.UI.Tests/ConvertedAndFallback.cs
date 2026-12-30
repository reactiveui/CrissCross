// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What a converter gave for a brush and for another value.</summary>
/// <param name="Converted">What the brush gave.</param>
/// <param name="Fallback">What the other value gave.</param>
[System.Diagnostics.DebuggerDisplay("ConvertedAndFallback: {ToString(),nq}")]
internal readonly record struct ConvertedAndFallback(object Converted, object Fallback);
