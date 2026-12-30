// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Click handling of <c>HyperlinkButton</c>.</summary>
public sealed partial class HyperlinkButtonPropertyTests
{
    /// <summary>A button with no address still raises its click.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClick_WithoutAnAddress_StillRaisesTheClick()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, 4].Sample(
                static presses =>
                {
                    ProbedLink link = new();
                    var clicks = 0;
                    link.Click += (_, _) => clicks++;
                    for (var i = 0; i < presses; i++)
                    {
                        link.Press();
                    }

                    return clicks == presses;
                },
                threads: 1,
                iter: 8);
            return true;
        }
    }

    /// <summary>A link the test can press.</summary>
    private sealed class ProbedLink : HyperlinkButton
    {
        /// <summary>Presses the link.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnClick();
    }
}
