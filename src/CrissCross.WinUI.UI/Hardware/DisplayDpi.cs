// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Hardware;
#else
namespace CrissCross.WinUI.UI.Hardware;
#endif

/// <summary>Stores DPI information from which a visual or <see cref="UIElement"/> is rendered.</summary>
/// <param name="DpiX"> Gets the DPI on the X axis. </param>
/// <param name="DpiY"> Gets the DPI on the Y axis. </param>
/// <param name="DpiScaleX"> Gets the DPI scale on the X axis. </param>
/// <param name="DpiScaleY"> Gets the DPI scale on the Y axis. </param>
[System.Diagnostics.DebuggerDisplay("DisplayDpi: {DpiX}")]
public readonly partial record struct DisplayDpi(int DpiX, int DpiY, double DpiScaleX, double DpiScaleY)
;
