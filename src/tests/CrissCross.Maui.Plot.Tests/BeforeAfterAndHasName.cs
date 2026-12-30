// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>SettingsOpenBeforeDataAddsSeriesEditors</c> and the tests like it compare: before, after and has name.</summary>
/// <param name="Before">The before.</param>
/// <param name="After">The after.</param>
/// <param name="HasName">The has name.</param>
[System.Diagnostics.DebuggerDisplay("BeforeAfterAndHasName: {ToString(),nq}")]
internal readonly record struct BeforeAfterAndHasName(int Before, int After, bool HasName);
