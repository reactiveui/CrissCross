// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The settings written to a slider.</summary>
/// <param name="Step">The small change.</param>
/// <param name="Red">The red channel.</param>
/// <param name="Alpha">The alpha channel.</param>
internal readonly record struct SliderSetting(int Step, int Red, int Alpha);
