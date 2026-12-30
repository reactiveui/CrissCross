// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ApplyAndReconnectKeepsValidDeliverySettings</c> and the tests like it compare: first selected item and second selected item.</summary>
/// <param name="FirstSelectedItem">The first selected item.</param>
/// <param name="SecondSelectedItem">The second selected item.</param>
[System.Diagnostics.DebuggerDisplay("ApplyAndReconnectKeepsValidDeliverySettingsObservation: {ToString(),nq}")]
internal readonly record struct ApplyAndReconnectKeepsValidDeliverySettingsObservation(object FirstSelectedItem, object SecondSelectedItem);
