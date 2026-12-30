// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>InitializeAcceptsAnyColorText</c> and the tests like it compare: text and expected.</summary>
/// <param name="Text">The text.</param>
/// <param name="Expected">The expected.</param>
[System.Diagnostics.DebuggerDisplay("TextAndExpected: {ToString(),nq}")]
internal readonly record struct TextAndExpected(string Text, string Expected);
