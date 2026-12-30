// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The resource keys of three brushes of a control.</summary>
/// <param name="Background">The key of the background.</param>
/// <param name="Foreground">The key of the foreground.</param>
/// <param name="Other">The key of the third brush.</param>
[System.Diagnostics.DebuggerDisplay("BrushKeys: {ToString(),nq}")]
internal readonly record struct BrushKeys(string? Background, string? Foreground, string? Other);
