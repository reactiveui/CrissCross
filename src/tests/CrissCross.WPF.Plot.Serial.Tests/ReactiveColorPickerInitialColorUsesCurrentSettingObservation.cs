// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ReactiveColorPickerInitialColorUsesCurrentSetting</c> and the tests like it compare: color, red, green and blue.</summary>
/// <param name="Color">The color.</param>
/// <param name="Red">The red.</param>
/// <param name="Green">The green.</param>
/// <param name="Blue">The blue.</param>
[System.Diagnostics.DebuggerDisplay("ReactiveColorPickerInitialColorUsesCurrentSettingObservation: {ToString(),nq}")]
internal readonly record struct ReactiveColorPickerInitialColorUsesCurrentSettingObservation(string Color, byte Red, byte Green, byte Blue);
