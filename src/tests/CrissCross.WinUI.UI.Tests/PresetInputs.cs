// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The inputs of a range picker after a preset.</summary>
/// <param name="Start">The start input.</param>
/// <param name="End">The end input.</param>
/// <param name="SelectedPreset">The selected preset.</param>
/// <param name="CurrentRange">The range in use.</param>
[System.Diagnostics.DebuggerDisplay("PresetInputs: {ToString(),nq}")]
internal readonly record struct PresetInputs(
    DateTimeOffset? Start,
    DateTimeOffset? End,
    DateTimeRangePreset SelectedPreset,
    DateTimeRange CurrentRange);
