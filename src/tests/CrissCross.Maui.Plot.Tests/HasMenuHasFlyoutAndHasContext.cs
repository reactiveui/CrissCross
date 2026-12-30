// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>DisabledMenuStaysOff</c> and the tests like it compare: has menu, has flyout and has context.</summary>
/// <param name="HasMenu">The has menu.</param>
/// <param name="HasFlyout">The has flyout.</param>
/// <param name="HasContext">The has context.</param>
[System.Diagnostics.DebuggerDisplay("HasMenuHasFlyoutAndHasContext: {ToString(),nq}")]
internal readonly record struct HasMenuHasFlyoutAndHasContext(bool HasMenu, bool HasFlyout, bool HasContext);
