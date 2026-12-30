// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>GridViewRowPresenter</c>.</summary>
public sealed class GridViewRowPresenterPropertyTests
{
    /// <summary>The largest number of values in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies laying out either presenter brings each column width inside its bounds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GridViewPresenters_HoldColumnsInsideTheirBounds()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Widest = 200;
            var length = Gen.Int[1, Widest];
            Gen.Select(length, length, length, Gen.Bool, Drawn.Of<int, int, int, bool>).Array[0, Most].Sample(
                static specs =>
                {
                    var columns = new GridViewColumnCollection();
                    foreach (var (width, first, second, _) in specs)
                    {
                        columns.Add(new Ui.GridViewColumn { Width = width, MinWidth = Math.Min(first, second), MaxWidth = Math.Max(first, second), });
                    }

                    var size = new System.Windows.Size(Widest * Most, Widest);
                    var useHeader = specs.Length > 0 && specs[0].Fourth;
                    FrameworkElement presenter = useHeader
                        ? new Ui.GridViewHeaderRowPresenter { Columns = columns }
                        : new Ui.GridViewRowPresenter { Columns = columns };
                    presenter.Measure(size);
                    presenter.Arrange(new(size));
                    for (var i = 0; i < specs.Length; i++)
                    {
                        var (width, first, second, _) = specs[i];
                        var expected = Math.Clamp(width, Math.Min(first, second), Math.Max(first, second));
                        if (!DoubleComparison.AreClose(columns[i].Width, expected))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }
}
