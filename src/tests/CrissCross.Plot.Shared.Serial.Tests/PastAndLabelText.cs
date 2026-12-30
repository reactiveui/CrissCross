// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>CrosshairFollowsThePointerAnywhere</c> and the tests like it compare: past and label text.</summary>
/// <param name="Past">The past.</param>
/// <param name="LabelText">The label text.</param>
[System.Diagnostics.DebuggerDisplay("PastAndLabelText: {ToString(),nq}")]
internal readonly record struct PastAndLabelText(string Past, string LabelText);
