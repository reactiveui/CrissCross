// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.TaskBar;
using CrissCross.Reactive.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.Menu;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.TaskBar;
using CrissCross.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.WPF.UI.Styles.Controls.Menu;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>AlphaSlider</c>.</summary>
public sealed partial class AlphaSliderPropertyTests
{
    /// <summary>Verifies loading the markup again leaves each control as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markup_LoadsOnce()
    {
        var slider = new AlphaSlider();
        var bar = new AppBar();
        var display = new ColorDisplay();
        var sliders = new ColorSliders();
        var time = new DateTimePicker();
        var hex = new HexColorTextBox();
        var hue = new HueSlider();
        var pad = new NumberPad(new NumericPushButton());
        var portable = new PortableColorPicker();
        var square = new SquarePicker();
        var area = new SquareSlider();
        var standard = new StandardColorPicker();
        var tree = new ReactiveTreeView();
        var context = new ContextStyles();
        var menu = new MenuStyles();

        // Unlike the controls, these dictionaries do not load themselves when constructed in code.
        context.InitializeComponent();
        menu.InitializeComponent();
        var keys = context.Count + menu.Count;
        Gen.Const(0).Sample(
            _ =>
            {
                var before = slider.Content;
                slider.InitializeComponent();
                bar.InitializeComponent();
                display.InitializeComponent();
                sliders.InitializeComponent();
                time.InitializeComponent();
                hex.InitializeComponent();
                hue.InitializeComponent();
                pad.InitializeComponent();
                portable.InitializeComponent();
                square.InitializeComponent();
                area.InitializeComponent();
                standard.InitializeComponent();
                tree.InitializeComponent();
                context.InitializeComponent();
                menu.InitializeComponent();
                return ReferenceEquals(before, slider.Content) && context.Count + menu.Count == keys;
            },
            iter: 2,
            threads: 1);
        pad.Dispose();
        await Assert.That(keys > 0).IsTrue();
    }
}
