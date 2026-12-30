// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>YAxisNameNeedsNamesAndColors</c> and the tests like it compare: kept and count.</summary>
/// <param name="Kept">The kept.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("KeptAndCount: {ToString(),nq}")]
internal readonly record struct KeptAndCount(bool Kept, int Count);
