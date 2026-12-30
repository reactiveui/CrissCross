// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>TypedValueIsUsedWhenItMakesSense</c> and the tests like it compare: first and get setting result.</summary>
/// <param name="First">The first.</param>
/// <param name="GetSettingResult">The get setting result.</param>
[System.Diagnostics.DebuggerDisplay("TypedValueIsUsedWhenItMakesSenseObservation: {ToString(),nq}")]
internal readonly record struct TypedValueIsUsedWhenItMakesSenseObservation(string First, string GetSettingResult);
