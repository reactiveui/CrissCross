// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using Ui = CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using Ui = CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using Ui = CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using Ui = CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>TreeGrid</c>.</summary>
public sealed partial class TreeGridPropertyTests
{
    /// <summary>The largest number of headers added in one sample.</summary>
    private const int MostForTreeGridHeaders = 6;

    /// <summary>Verifies headers added to one grid do not appear in another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Headers_AreNotSharedBetweenGrids()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, MostForTreeGridHeaders].Sample(
                static count =>
                {
                    var first = new Ui.TreeGrid();
                    var second = new Ui.TreeGrid();
                    for (var i = 0; i < count; i++)
                    {
                        first.Headers.Add(new());
                    }

                    return first.Headers.Count == count && second.Headers.Count == 0;
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }
}
