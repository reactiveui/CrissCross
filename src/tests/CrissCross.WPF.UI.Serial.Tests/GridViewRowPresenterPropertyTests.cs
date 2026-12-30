// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that the row presenters keep each column within its limits while they lay out.</summary>
public sealed class GridViewRowPresenterPropertyTests
{
    /// <summary>The widest column or limit drawn.</summary>
    private const int Widest = 300;

    /// <summary>Widths and limits, with limits that may cross.</summary>
    private static readonly Gen<Drawn<int, int, int>[]> Limits =
        Gen.Select(Gen.Int[0, Widest], Gen.Int[0, Widest], Gen.Int[0, Widest], Drawn.Of<int, int, int>).Array[1, 4];

    /// <summary>Verifies laying out rows holds every column within its limits, the minimum winning.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RowPresenter_HoldsColumnsWithinTheirLimits()
    {
        var presenter = new RowPresenter();
        await Assert.That(HoldsWhileShown(presenter, static (element, columns) => element.Columns = columns)
            && presenter.Measures > 0
            && presenter.Arranges > 0).IsTrue();
    }

    /// <summary>Verifies laying out headers holds every column within its limits, the minimum winning.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderRowPresenter_HoldsColumnsWithinTheirLimits()
    {
        var presenter = new HeaderPresenter();
        await Assert.That(HoldsWhileShown(presenter, static (element, columns) => element.Columns = columns)
            && presenter.Measures > 0
            && presenter.Arranges > 0).IsTrue();
    }

    /// <summary>Shows a presenter and lays out generated columns in it.</summary>
    /// <typeparam name="T">The presenter type.</typeparam>
    /// <param name="presenter">The presenter.</param>
    /// <param name="give">Gives the presenter its columns.</param>
    /// <returns>Whether every column ended within its limits.</returns>
    private static bool HoldsWhileShown<T>(T presenter, Action<T, System.Windows.Controls.GridViewColumnCollection> give)
        where T : FrameworkElement
    {
        var window = new System.Windows.Window { Content = presenter };
        try
        {
            window.Show();
            window.UpdateLayout();
            Limits.Sample(
                drawn =>
                {
                    var columns = new System.Windows.Controls.GridViewColumnCollection();
                    foreach (var limits in drawn)
                    {
                        columns.Add(new GridViewColumn { Width = limits.First, MinWidth = limits.Second, MaxWidth = limits.Third });
                    }

                    // A plain column has no limits and keeps its width.
                    columns.Add(new() { Width = Widest });
                    give(presenter, columns);
                    presenter.InvalidateMeasure();
                    window.UpdateLayout();
                    return Held(drawn, columns);
                },
                iter: 20,
                threads: 1);
            return true;
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the width of each column against its limits.</summary>
    /// <param name="drawn">The widths and limits drawn.</param>
    /// <param name="columns">The columns after layout.</param>
    /// <returns>Whether each column has the width its limits allow.</returns>
    private static bool Held(Drawn<int, int, int>[] drawn, System.Windows.Controls.GridViewColumnCollection columns)
    {
        for (var i = 0; i < drawn.Length; i++)
        {
            if ((int)columns[i].Width != Math.Max(drawn[i].Second, Math.Min(drawn[i].First, drawn[i].Third)))
            {
                return false;
            }
        }

        return (int)columns[drawn.Length].Width == Widest;
    }

    /// <summary>Counts the layout steps of the row presenter.</summary>
    private sealed class RowPresenter : GridViewRowPresenter
    {
        /// <summary>Gets how often the row was measured.</summary>
        internal int Measures { get; private set; }

        /// <summary>Gets how often the row was arranged.</summary>
        internal int Arranges { get; private set; }

        /// <inheritdoc />
        protected override Size MeasureOverride(Size constraint)
        {
            Measures++;
            return base.MeasureOverride(constraint);
        }

        /// <inheritdoc />
        protected override Size ArrangeOverride(Size arrangeSize)
        {
            Arranges++;
            return base.ArrangeOverride(arrangeSize);
        }
    }

    /// <summary>Counts the layout steps of the header row presenter.</summary>
    private sealed class HeaderPresenter : GridViewHeaderRowPresenter
    {
        /// <summary>Gets how often the headers were measured.</summary>
        internal int Measures { get; private set; }

        /// <summary>Gets how often the headers were arranged.</summary>
        internal int Arranges { get; private set; }

        /// <inheritdoc />
        protected override Size MeasureOverride(Size constraint)
        {
            Measures++;
            return base.MeasureOverride(constraint);
        }

        /// <inheritdoc />
        protected override Size ArrangeOverride(Size arrangeSize)
        {
            Arranges++;
            return base.ArrangeOverride(arrangeSize);
        }
    }
}
