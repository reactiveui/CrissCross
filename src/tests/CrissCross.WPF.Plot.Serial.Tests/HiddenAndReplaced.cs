// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ScatterSettingsApplyAfterNewData</c> and the tests like it compare: hidden and replaced.</summary>
/// <param name="Hidden">The hidden.</param>
/// <param name="Replaced">The replaced.</param>
[System.Diagnostics.DebuggerDisplay("HiddenAndReplaced: {ToString(),nq}")]
internal readonly record struct HiddenAndReplaced(HiddenAndReplacedIsVisibleAndFillColor Hidden, HiddenAndReplacedIsVisibleAndFillColor Replaced);
