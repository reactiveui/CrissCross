// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Size = Windows.Foundation.Size;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.VirtualizingWrapPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.VirtualizingWrapPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the sizes and the turning of <c>VirtualizingWrapPanel</c>.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The side of a viewer that shows every item.</summary>
    private const double ViewSide = 800D;

    /// <summary>Items are arranged at their own size, or share the row when they stretch.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CalculateChildArrangeSize_SharesTheRowWhenStretching() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ArrangeProbe(),
            Gen.Select(
                Gen.Int[1, 200],
                Gen.Int[1, 200],
                Gen.Int[0, 8],
                Gen.Int[0, 1000],
                Gen.Bool,
                static (width, height, perRow, row, stretch) => new ArrangeCase(width, height, perRow, row, stretch)),
            static (panel, input) =>
            {
                panel.StretchItems = input.Stretch;
                var actual = panel.ArrangeSize(new(input.Width, input.Height), input.PerRow, new(input.Row, input.Row));
                var width = input.Stretch && input.PerRow > 0 ? (double)input.Row / input.PerRow : input.Width;
                return DoubleComparison.AreClose(actual.Width, (float)width) && DoubleComparison.AreClose(actual.Height, input.Height);
            })).IsTrue();

    /// <summary>Each change of the direction is reported once, and setting the same direction is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnOrientationChanged_ReportsEachTurn() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ArrangeProbe(),
            Gen.Enum<Orientation>().Array[1, 8],
            static (panel, turns) =>
            {
                foreach (var turn in turns)
                {
                    var expected = panel.Turns + (panel.Orientation == turn ? 0 : 1);
                    panel.Orientation = turn;
                    if (panel.Turns != expected)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Layout realizes the items in view and measures them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RealizeItems_RealizesAndMeasuresTheItemsInView() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Int[1, 12], Gen.Int[10, 60], static (items, side) => new ItemsAndSide(items, side)),
            static (host, input) =>
            {
                var panel = new ArrangeProbe { ItemSize = new(input.Side, input.Side), ItemsSource = new int[input.Items] };
                _ = ShownSamples.Place(host, new ScrollViewer { Width = ViewSide, Height = ViewSide, Content = panel });
                host.UpdateLayout();
                return panel.Realizations > 0
                    && panel.TryGetElement(0) is { } first
                    && first.DesiredSize.Width <= input.Side
                    && first.DesiredSize.Height <= input.Side
                    && panel.TryGetElement(input.Items - 1) is not null;
            })).IsTrue();

    /// <summary>The settings of one arrangement.</summary>
    /// <param name="Width">The width of an item.</param>
    /// <param name="Height">The height of an item.</param>
    /// <param name="PerRow">The items in a row.</param>
    /// <param name="Row">The width of the row.</param>
    /// <param name="Stretch">Whether items stretch.</param>
    private readonly record struct ArrangeCase(int Width, int Height, int PerRow, int Row, bool Stretch);

    /// <summary>A number of items and the side of each.</summary>
    /// <param name="Items">The number of items.</param>
    /// <param name="Side">The side of an item.</param>
    private readonly record struct ItemsAndSide(int Items, int Side);

    /// <summary>Reaches the protected members.</summary>
    private sealed class ArrangeProbe : Subject
    {
        /// <summary>Gets the number of turns.</summary>
        internal int Turns { get; private set; }

        /// <summary>Gets the number of realizations.</summary>
        internal int Realizations { get; private set; }

        /// <summary>Works out the size an item is arranged at.</summary>
        /// <param name="child">The size of an item.</param>
        /// <param name="perRow">The items in a row.</param>
        /// <param name="final">The size of the panel.</param>
        /// <returns>The size.</returns>
        internal Size ArrangeSize(Size child, int perRow, Size final)
        {
            ChildSize = child;
            ItemsPerRowCount = perRow;
            return CalculateChildArrangeSize(final);
        }

        /// <inheritdoc/>
        protected override void OnOrientationChanged()
        {
            Turns++;
            base.OnOrientationChanged();
        }

        /// <inheritdoc/>
        protected override void RealizeItems(VirtualizingLayoutContext context, Size availableSize)
        {
            Realizations++;
            base.RealizeItems(context, availableSize);
        }
    }
}
