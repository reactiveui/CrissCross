// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>SaveImageReportsTheResult</c> and the tests like it compare: title and failed.</summary>
/// <param name="Title">The title.</param>
/// <param name="Failed">The failed.</param>
[System.Diagnostics.DebuggerDisplay("TitleAndFailed: {ToString(),nq}")]
internal readonly record struct TitleAndFailed(string Title, string Failed);
