// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>ButtonSwitchesAndSwitchesBack</c> and the tests like it compare: first, second and is on result.</summary>
/// <param name="First">The first.</param>
/// <param name="Second">The second.</param>
/// <param name="IsOnResult">The is on result.</param>
[System.Diagnostics.DebuggerDisplay("ButtonSwitchesAndSwitchesBackObservation: {ToString(),nq}")]
internal readonly record struct ButtonSwitchesAndSwitchesBackObservation(bool First, bool Second, bool IsOnResult);
