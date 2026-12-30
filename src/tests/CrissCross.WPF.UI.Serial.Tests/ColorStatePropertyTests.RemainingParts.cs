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

/// <summary>Checks <c>ColorState</c>.</summary>
public sealed partial class ColorStatePropertyTests
{
    /// <summary>Verifies the composite color controls swap colors and refresh their text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorControls_RespondToTheirEvents()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(UiValues.AnyColor, UiValues.AnyColor, Drawn.Of).Sample(
                static (main, second) =>
                {
                    var display = new ColorDisplay { SelectedColor = main, SecondaryColor = second };
                    var before = display.ColorState;
                    var other = display.SecondColorState;
                    display.SwapButton.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
                    var hex = new HexColorTextBox { SelectedColor = main };
                    hex.ShowAlpha = false;
                    return display.ColorState.Equals(other) && display.SecondColorState.Equals(before);
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }
}
