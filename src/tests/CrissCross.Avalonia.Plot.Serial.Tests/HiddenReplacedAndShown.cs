// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>ScatterSettingsApplyAfterNewData</c> and the tests like it compare: hidden, replaced and shown.</summary>
/// <param name="Hidden">The hidden.</param>
/// <param name="Replaced">The replaced.</param>
/// <param name="Shown">The shown.</param>
[System.Diagnostics.DebuggerDisplay("HiddenReplacedAndShown: {ToString(),nq}")]
internal readonly record struct HiddenReplacedAndShown(
    HiddenReplacedAndShownIsVisibleAndFillColor Hidden,
    HiddenReplacedAndShownIsVisibleAndFillColor Replaced,
    bool Shown);
