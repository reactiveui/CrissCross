// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.TaskBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.TaskBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The progress state read by handle and by window.</summary>
/// <param name="ByHandle">The state read by handle.</param>
/// <param name="ByWindow">The state read by window.</param>
[System.Diagnostics.DebuggerDisplay("HandleAndWindowStates: {ToString(),nq}")]
internal readonly record struct HandleAndWindowStates(TaskBarProgressState ByHandle, TaskBarProgressState ByWindow);
