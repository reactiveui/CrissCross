// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>A message a validation summary is given.</summary>
/// <param name="Severity">How serious it is.</param>
/// <param name="Text">What it says.</param>
[System.Diagnostics.DebuggerDisplay("ValidationLine: {Severity}")]
internal readonly record struct ValidationLine(ValidationSeverity Severity, string Text);
