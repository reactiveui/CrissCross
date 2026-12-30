// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>SeriesKeepTheOrderTheyWereAddedIn</c> and the tests like it compare: settings, setting colors, line colors and object colors.</summary>
/// <param name="Settings">The settings.</param>
/// <param name="SettingColors">The setting colors.</param>
/// <param name="LineColors">The line colors.</param>
/// <param name="ObjectColors">The object colors.</param>
[System.Diagnostics.DebuggerDisplay("SeriesKeepTheOrderTheyWereAddedInObservation: {ToString(),nq}")]
internal readonly record struct SeriesKeepTheOrderTheyWereAddedInObservation(
    string[] Settings,
    string[] SettingColors,
    string?[] LineColors,
    string?[] ObjectColors);
