// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Library = CrissCross.Reactive.Avalonia.UI.Controls.Anchor;
#else
using CrissCross.Avalonia.UI.Controls;
using Library = CrissCross.Avalonia.UI.Controls.Anchor;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Anchor</c>.</summary>
public sealed partial class AnchorPropertyTests
{
    /// <summary>Checks each click of a link with no address is still reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnClick_ReportsEachClickWithoutAnAddress() =>
        await Assert.That(static () => Gen.Int[1, Registration.Samples].Sample(
            static clicks =>
            {
                ProbeAnchor anchor = new() { NavigateUri = string.Empty };
                var heard = 0;
                anchor.Click += (_, _) => heard++;
                for (var i = 0; i < clicks; i++)
                {
                    anchor.Press();
                }

                return heard == clicks;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A link which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbeAnchor: {NavigateUri}")]
    private sealed class ProbeAnchor : Library
    {
        /// <summary>Clicks the link.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnClick();
    }
}
