// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>SourcesReplaceClearAndDisposeReleaseObservers</c> and the tests like it compare: initial, old released, name, cleared, second released, disposed and
/// connection.
/// </summary>
/// <param name="Initial">The initial.</param>
/// <param name="OldReleased">The old released.</param>
/// <param name="Name">The name.</param>
/// <param name="Cleared">The cleared.</param>
/// <param name="SecondReleased">The second released.</param>
/// <param name="Disposed">The disposed.</param>
/// <param name="Connection">The connection.</param>
[System.Diagnostics.DebuggerDisplay("SourcesReplaceClearAndDisposeReleaseObserversObservation: {ToString(),nq}")]
internal readonly record struct SourcesReplaceClearAndDisposeReleaseObserversObservation(
    int Initial,
    bool OldReleased,
    string Name,
    int Cleared,
    bool SecondReleased,
    bool Disposed,
    IReactivePlotConnection? Connection);
