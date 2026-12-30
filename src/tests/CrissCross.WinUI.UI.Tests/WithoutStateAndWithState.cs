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

/// <summary>What <c>SetValueStoresTheStateItShows</c> and the tests like it compare: without state and with state.</summary>
/// <param name="WithoutState">The without state.</param>
/// <param name="WithState">The with state.</param>
[System.Diagnostics.DebuggerDisplay("WithoutStateAndWithState: {ToString(),nq}")]
internal readonly record struct WithoutStateAndWithState(TaskBarProgressState WithoutState, TaskBarProgressState WithState);
