// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests.WinUiLayout;
#else
namespace CrissCross.WinUI.UI.Tests.WinUiLayout;
#endif

/// <summary>What <c>Spacing</c> and the tests like it compare: inner and outer.</summary>
/// <param name="Inner">The inner.</param>
/// <param name="Outer">The outer.</param>
[System.Diagnostics.DebuggerDisplay("InnerAndOuter: {ToString(),nq}")]
internal readonly record struct InnerAndOuter(double Inner, double Outer);
