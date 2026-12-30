// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>What a new navigation form and its frame report.</summary>
/// <param name="NavigateBackIsEnabled">The back setting of the form.</param>
/// <param name="FrameEnabled">The back setting of the frame.</param>
/// <param name="NavigationFrameDock">The dock setting of the form.</param>
/// <param name="FrameDock">The dock of the frame.</param>
/// <param name="HostName">The host name.</param>
/// <param name="Text">The title.</param>
/// <param name="Width">The client width.</param>
/// <param name="Height">The client height.</param>
[System.Diagnostics.DebuggerDisplay("FormDefaults: {NavigateBackIsEnabled}")]
internal readonly record struct FormDefaults(bool NavigateBackIsEnabled, bool? FrameEnabled, DockStyle NavigationFrameDock, DockStyle FrameDock, string? HostName, string Text, int Width, int Height);
