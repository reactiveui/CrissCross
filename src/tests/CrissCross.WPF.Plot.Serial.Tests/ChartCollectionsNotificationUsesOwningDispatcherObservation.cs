// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>ChartCollectionsNotificationUsesOwningDispatcher</c> and the tests like it compare: received, on dispatcher, initially empty and view empty.
/// </summary>
/// <param name="Received">The received.</param>
/// <param name="OnDispatcher">The on dispatcher.</param>
/// <param name="InitiallyEmpty">The initially empty.</param>
/// <param name="ViewEmpty">The view empty.</param>
[System.Diagnostics.DebuggerDisplay("ChartCollectionsNotificationUsesOwningDispatcherObservation: {ToString(),nq}")]
internal readonly record struct ChartCollectionsNotificationUsesOwningDispatcherObservation(
    bool Received,
    bool OnDispatcher,
    bool InitiallyEmpty,
    bool ViewEmpty);
