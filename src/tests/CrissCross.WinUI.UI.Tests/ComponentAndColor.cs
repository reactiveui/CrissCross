// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The component a slider shows and the colour it shows it for.</summary>
/// <param name="Component">The component.</param>
/// <param name="Color">The colour.</param>
internal readonly record struct ComponentAndColor(string Component, Windows.UI.Color Color);
