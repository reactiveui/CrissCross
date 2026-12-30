// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>SettingsRebuildNotificationBurstCoalescesNativeRebuild</c> and the tests like it compare: added and expected.</summary>
/// <param name="Added">The added.</param>
/// <param name="Expected">The expected.</param>
[System.Diagnostics.DebuggerDisplay("AddedAndExpected: {ToString(),nq}")]
internal readonly record struct AddedAndExpected(int Added, int Expected);
