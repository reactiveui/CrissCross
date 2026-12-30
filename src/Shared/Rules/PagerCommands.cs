// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>The commands of a data pager.</summary>
/// <param name="First">Moves to the first page.</param>
/// <param name="Previous">Moves back a page.</param>
/// <param name="Next">Moves on a page.</param>
/// <param name="Last">Moves to the last page.</param>
[System.Diagnostics.DebuggerDisplay("PagerCommands")]
internal readonly record struct PagerCommands(StateCommand First, StateCommand Previous, StateCommand Next, StateCommand Last);
