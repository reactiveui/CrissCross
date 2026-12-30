// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>A control and what its theme ought to make of it.</summary>
/// <param name="Create">Makes the control.</param>
/// <param name="Expected">Its style key, followed by <c>built</c> when the theme gives it a template.</param>
[System.Diagnostics.DebuggerDisplay("ThemedControl: {Expected}")]
internal readonly record struct ThemedControl(Func<Control> Create, string Expected);
