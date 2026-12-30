// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>The commands of a stepper.</summary>
/// <param name="Previous">Moves back a step.</param>
/// <param name="Next">Moves on a step.</param>
[System.Diagnostics.DebuggerDisplay("StepperCommands")]
internal readonly record struct StepperCommands(StateCommand Previous, StateCommand Next);
