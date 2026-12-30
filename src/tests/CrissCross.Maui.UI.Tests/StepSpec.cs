// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>The settings of a step.</summary>
/// <param name="Status">Its status.</param>
/// <param name="Enabled">Whether it can be chosen.</param>
/// <param name="Leave">Whether it may be left.</param>
/// <param name="Optional">Whether it may be skipped.</param>
[System.Diagnostics.DebuggerDisplay("StepSpec: {Status}")]
internal readonly record struct StepSpec(StepStatus Status, bool Enabled, bool Leave, bool Optional);
