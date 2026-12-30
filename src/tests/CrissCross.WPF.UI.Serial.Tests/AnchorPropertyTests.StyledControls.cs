// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using Ui = CrissCross.Reactive.WPF.UI.Controls;
#else
using Ui = CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Anchor</c>.</summary>
public sealed partial class AnchorPropertyTests
{
    /// <summary>The largest offered size.</summary>
    private const int Largest = 600;

    /// <summary>Creates one of each styled control.</summary>
    private static readonly Func<FrameworkElement>[] Factories =
    [
        static () => new Ui.Anchor(),
        static () => new Ui.AsyncCommandButton(),
        static () => new Ui.Border(),
        static () => new Ui.Calendar(),
        static () => new Ui.CheckBox(),
        static () => new Ui.ComboBox(),
        static () => new Ui.DataGrid(),
        static () => new Ui.GelButton(),
        static () => new Ui.GelRepeatButton(),
        static () => new Ui.GelToggleButton(),
        static () => new Ui.Grid(),
        static () => new Ui.GridViewHeaderRowPresenter(),
        static () => new Ui.GridViewRowPresenter(),
        static () => new Ui.GroupBox(),
        static () => new Ui.Label(),
        static () => new Ui.ListViewItem(),
        static () => new Ui.LoadingScreen(),
        static () => new Ui.MenuItem(),
        static () => new Ui.NavigationViewItemSeparator(),
        static () => new Ui.Page(),
        static () => new Ui.RadioButton(),
        static () => new Ui.StackPanel(),
        static () => new Ui.TabView(),
        static () => new Ui.TabViewItem(),
        static () => new Ui.TreeGridItem(),
        static () => new Ui.TreeView(),
        static () => new Ui.TreeViewItem(),
        static () => new Ui.FontIcon { Glyph = "a" },
        static () => new Ui.ImageIcon(),
        static () => new Ui.SymbolIcon(Ui.SymbolRegular.Add24),
        static () => new Ui.RaisedBorder(),
        static () => new Ui.ClientAreaBorder(),
        static () => new Ui.DynamicScrollViewer(),
        static () => new Ui.DynamicScrollBar(),
        static () => new Ui.PassiveScrollViewer(),
        static () => new Ui.ProgressRing(),
        static () => new Ui.CircularGauge(),
        static () => new Ui.CardControl(),
        static () => new Ui.CardColor(),
        static () => new Ui.Image(),
        static () => new Ui.GifImage(),
    ];

    /// <summary>Verifies every control can be styled, measured and arranged in any space.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Controls_LayOutInAnySpace()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            foreach (var create in Factories)
            {
                var control = create();
                _ = control.ApplyTemplate();
                Gen.Select(Gen.Int[0, Largest], Gen.Int[0, Largest], Drawn.Of).Sample(
                    (width, height) =>
                    {
                        var size = new System.Windows.Size(width, height);
                        control.Measure(size);
                        control.Arrange(new(size));
                        return control.DesiredSize.Width <= width && control.DesiredSize.Height <= height
                            && control.IsMeasureValid;
                    },
                    iter: 5,
                    threads: 1);
            }

            return true;
        }
    }
}
