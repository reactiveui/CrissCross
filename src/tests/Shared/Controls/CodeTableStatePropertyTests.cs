// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decompression;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decompression;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Decompression;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.Decompression;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>CodeTableState</c>.</summary>
public sealed class CodeTableStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<CodeTableState>[] Members =
    [
        StateChanges.Member(
            static (CodeTableState state, int value) => state with { Count = value },
            static state => state.Count,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (CodeTableState state, int value) => state with { CodeLength = value },
            static state => state.CodeLength,
            [0, 1, int.MaxValue]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(CodeTableState), Members)).ThrowsNothing();
}
