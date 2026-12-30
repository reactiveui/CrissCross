// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>AppearanceReplaceAndDisposeStopsOldNotifications</c> and the tests like it compare: updated, has new choice and final.</summary>
/// <param name="Updated">The updated.</param>
/// <param name="HasNewChoice">The has new choice.</param>
/// <param name="Final">The final.</param>
[System.Diagnostics.DebuggerDisplay("UpdatedHasNewChoiceAndFinal: {ToString(),nq}")]
internal readonly record struct UpdatedHasNewChoiceAndFinal(string Updated, bool HasNewChoice, string Final);
