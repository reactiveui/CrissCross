// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>An axis rule that only records when it was applied.</summary>
/// <param name="calls">Where each call's before-the-layout flag is recorded.</param>
internal sealed class RecordingAxisRule(List<bool> calls) : IAxisRule
{
    /// <summary>Records the call.</summary>
    /// <param name="rp">The drawing.</param>
    /// <param name="beforeLayout">Whether the layout is still to come.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Apply(RenderPack rp, bool beforeLayout) => calls.Add(beforeLayout);
}
