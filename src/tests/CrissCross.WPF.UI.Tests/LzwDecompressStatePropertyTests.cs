// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
using CrissCross.WPF.UI.Controls.Decompression;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>LzwDecompressState</c>.</summary>
public sealed class LzwDecompressStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<LzwDecompressState>[] Members =
    [
        StateChanges.Member(
            static (LzwDecompressState state, LzwEntry[]? value) => state with { Entries = value },
            static state => state.Entries,
            StateValues.OrNull([Array.Empty<LzwEntry>(), new LzwEntry[1]])),
        StateChanges.Member(
            static (LzwDecompressState state, int value) => state with { Given = value },
            static state => state.Given,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (LzwDecompressState state, BitReader value) => state with { Reader = value },
            static state => state.Reader,
            [default(BitReader), BitReader.Start with { BitPosition = 1 }]),
        StateChanges.Member(
            static (LzwDecompressState state, CodeTableState value) => state with { Table = value },
            static state => state.Table,
            [default(CodeTableState), new CodeTableState(1, 1)]),
        StateChanges.Member(
            static (LzwDecompressState state, int value) => state with { PreviousCode = value },
            static state => state.PreviousCode,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (LzwDecompressState state, bool value) => state with { EndOfStream = value },
            static state => state.EndOfStream,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(LzwDecompressState), Members)).ThrowsNothing();
}
