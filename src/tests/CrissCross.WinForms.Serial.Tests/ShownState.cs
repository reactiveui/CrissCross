// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>What a host shows and how long its history is.</summary>
/// <param name="Content">The content.</param>
/// <param name="Count">The number of history entries.</param>
[System.Diagnostics.DebuggerDisplay("ShownState: {Content}")]
internal readonly record struct ShownState(object? Content, int Count);
