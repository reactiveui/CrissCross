// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>SettingsButtonOpensAndCloses</c> and the tests like it compare: is closed, is open result and count panels result.</summary>
/// <param name="IsClosed">The is closed.</param>
/// <param name="IsOpenResult">The is open result.</param>
/// <param name="CountPanelsResult">The count panels result.</param>
[System.Diagnostics.DebuggerDisplay("SettingsButtonOpensAndClosesObservation: {ToString(),nq}")]
internal readonly record struct SettingsButtonOpensAndClosesObservation(bool IsClosed, bool IsOpenResult, int CountPanelsResult);
