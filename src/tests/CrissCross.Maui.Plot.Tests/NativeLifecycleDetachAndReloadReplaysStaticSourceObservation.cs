// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>NativeLifecycleDetachAndReloadReplaysStaticSource</c> and the tests like it compare: initial, detached, disconnected, still detached and restored.
/// </summary>
/// <param name="Initial">The initial.</param>
/// <param name="Detached">The detached.</param>
/// <param name="Disconnected">The disconnected.</param>
/// <param name="StillDetached">The still detached.</param>
/// <param name="Restored">The restored.</param>
[System.Diagnostics.DebuggerDisplay("NativeLifecycleDetachAndReloadReplaysStaticSourceObservation: {ToString(),nq}")]
internal readonly record struct NativeLifecycleDetachAndReloadReplaysStaticSourceObservation(
    int Initial,
    int Detached,
    bool Disconnected,
    int StillDetached,
    int Restored);
