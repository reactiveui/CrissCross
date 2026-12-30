// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>ChangesAreShownLaterWhenTheyMustBePosted</c> and the tests like it compare: before, after and late.</summary>
/// <param name="Before">The before.</param>
/// <param name="After">The after.</param>
/// <param name="Late">The late.</param>
[System.Diagnostics.DebuggerDisplay("BeforeAfterAndLate: {ToString(),nq}")]
internal readonly record struct BeforeAfterAndLate(string Before, string After, string Late);
