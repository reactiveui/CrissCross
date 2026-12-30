// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>What a navigation produced.</summary>
/// <typeparam name="T">The result type.</typeparam>
/// <param name="Value">The result, or <see langword="null"/> when it failed.</param>
/// <param name="Error">The failure, or <see langword="null"/> when it succeeded.</param>
[System.Diagnostics.DebuggerDisplay("Captured: {Value} {Error}")]
internal readonly record struct Captured<T>(T? Value, Exception? Error)
    where T : class;
