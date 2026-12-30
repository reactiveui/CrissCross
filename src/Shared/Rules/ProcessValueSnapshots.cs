// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive;
#endif

namespace CrissCross.ControlRules;

/// <summary>The snapshots the process value indicators share.</summary>
internal static class ProcessValueSnapshots
{
    /// <summary>The top of the range of an indicator with nothing to show.</summary>
    private const double EmptyMaximum = 100;

    /// <summary>Gets what an indicator shows before it is given a snapshot.</summary>
    internal static ProcessValueState Empty { get; } =
        new("Process value", null, string.Empty, 0D, EmptyMaximum, new() { IsGoodQuality = false });
}
