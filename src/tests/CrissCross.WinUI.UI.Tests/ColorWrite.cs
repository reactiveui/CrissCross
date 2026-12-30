// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>One write of a colour to a picker.</summary>
/// <param name="Kind">The way the colour is written.</param>
/// <param name="Color">The colour.</param>
internal readonly record struct ColorWrite(int Kind, Windows.UI.Color Color);
