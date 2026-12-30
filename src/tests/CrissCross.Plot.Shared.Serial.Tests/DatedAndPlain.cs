// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>ApplyMakesTheXAxisMatchTheValues</c> and the tests like it compare: dated and plain.</summary>
/// <param name="Dated">The dated.</param>
/// <param name="Plain">The plain.</param>
[System.Diagnostics.DebuggerDisplay("DatedAndPlain: {ToString(),nq}")]
internal readonly record struct DatedAndPlain(bool Dated, bool Plain);
