// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>MovedPointerLogsAListenerThatFails</c> and the tests like it compare: count and errors.</summary>
/// <param name="Count">The count.</param>
/// <param name="Errors">The errors.</param>
[System.Diagnostics.DebuggerDisplay("CountAndErrors: {ToString(),nq}")]
internal readonly record struct CountAndErrors(int Count, int Errors);
