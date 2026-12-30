// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>AddAddSeparatorClearFollowAList</c> and the tests like it compare: label and separator.</summary>
/// <param name="Label">The label.</param>
/// <param name="Separator">The separator.</param>
[System.Diagnostics.DebuggerDisplay("LabelAndSeparator: {ToString(),nq}")]
internal readonly record struct LabelAndSeparator(string? Label, bool Separator);
