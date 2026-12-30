// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>Settings</c> and the tests like it compare: property, read and value.</summary>
/// <param name="Property">The property.</param>
/// <param name="Read">The read.</param>
/// <param name="Value">The value.</param>
[System.Diagnostics.DebuggerDisplay("PropertyReadAndValue: {ToString(),nq}")]
internal readonly record struct PropertyReadAndValue(BindableProperty Property, Func<LiveChart, object?> Read, object? Value);
