// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>
/// What <c>ChangesFromAnotherThreadAreRaisedOnTheUiThreadInOrder</c> and the tests like it compare: failure, events, off ui, settings, setting colors, line
/// colors, object colors and menu.
/// </summary>
/// <param name="Failure">The failure.</param>
/// <param name="Events">The events.</param>
/// <param name="OffUi">The off ui.</param>
/// <param name="Settings">The settings.</param>
/// <param name="SettingColors">The setting colors.</param>
/// <param name="LineColors">The line colors.</param>
/// <param name="ObjectColors">The object colors.</param>
/// <param name="Menu">The menu.</param>
[System.Diagnostics.DebuggerDisplay("ChangesFromAnotherThreadAreRaisedOnTheUiThreadInOrderObservation: {ToString(),nq}")]
internal readonly record struct ChangesFromAnotherThreadAreRaisedOnTheUiThreadInOrderObservation(
    string Failure,
    int Events,
    int OffUi,
    string[] Settings,
    string[] SettingColors,
    string?[] LineColors,
    string?[] ObjectColors,
    string[] Menu);
