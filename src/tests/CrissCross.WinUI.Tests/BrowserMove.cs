// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>One step of a browser history run.</summary>
/// <param name="Step">What to do.</param>
/// <param name="Page">Which page to use.</param>
[System.Diagnostics.DebuggerDisplay("BrowserMove: {Step}")]
internal readonly record struct BrowserMove(BrowserStep Step, int Page);
