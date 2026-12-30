// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>ActionToggledUpdatesIconAndPreservesState</c> and the tests like it compare: initial, toggled, reopened, restored, initial state, toggled state and
/// restored state.
/// </summary>
/// <param name="Initial">The initial.</param>
/// <param name="Toggled">The toggled.</param>
/// <param name="Reopened">The reopened.</param>
/// <param name="Restored">The restored.</param>
/// <param name="InitialState">The initial state.</param>
/// <param name="ToggledState">The toggled state.</param>
/// <param name="RestoredState">The restored state.</param>
[System.Diagnostics.DebuggerDisplay("ActionToggledUpdatesIconAndPreservesStateObservation: {ToString(),nq}")]
internal readonly record struct ActionToggledUpdatesIconAndPreservesStateObservation(
    AppBarIcons Initial,
    AppBarIcons Toggled,
    AppBarIcons Reopened,
    AppBarIcons Restored,
    bool InitialState,
    bool ToggledState,
    bool RestoredState);
