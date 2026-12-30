// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Presenter =
#if REACTIVELIST_REACTIVE
    CrissCross.Reactive.WPF.UI.Controls.GridViewHeaderRowPresenter;
#else
    CrissCross.WPF.UI.Controls.GridViewHeaderRowPresenter;
#endif
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Protected member properties of the grid view header row.</summary>
public sealed class GridViewHeaderRowPresenterPropertyTests
{
    /// <summary>Laying the header row out measures and arranges it once the space is known.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureAndArrange_RunForTheSpaceGiven()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, 500], Gen.Int[1, 500], Drawn.Of).Sample(
                static (width, height) =>
                {
                    Probed row = new() { Columns = [] };
                    Size space = new(width, height);
                    row.Measure(space);
                    row.Arrange(new(space));
                    return row.Measures > 0 && row.Arranges > 0 && row.DesiredSize.Width <= width;
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>A row that counts its layout passes.</summary>
    private sealed class Probed : Presenter
    {
        /// <summary>Gets the number of measure passes.</summary>
        internal int Measures { get; private set; }

        /// <summary>Gets the number of arrange passes.</summary>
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
