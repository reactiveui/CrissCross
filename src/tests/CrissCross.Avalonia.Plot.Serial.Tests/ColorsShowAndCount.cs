// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>SaveConfigurationWithoutASeriesDoesNothing</c> and the tests like it compare: colors show and count.</summary>
/// <param name="ColorsShow">The colors show.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("ColorsShowAndCount: {ToString(),nq}")]
internal readonly record struct ColorsShowAndCount(bool ColorsShow, int Count);
