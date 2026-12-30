// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ControlMenuKeepsSettingsThatAreGivenAgain</c> and the tests like it compare: is disposed and count.</summary>
/// <param name="IsDisposed">The is disposed.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("ControlMenuKeepsSettingsThatAreGivenAgainIsDisposedAndCount: {ToString(),nq}")]
internal readonly record struct ControlMenuKeepsSettingsThatAreGivenAgainIsDisposedAndCount(bool IsDisposed, int Count);
