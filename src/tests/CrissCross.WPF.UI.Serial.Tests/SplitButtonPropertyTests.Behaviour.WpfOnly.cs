// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Button = System.Windows.Controls.Button;
using ToggleButton = CrissCross.Reactive.WPF.UI.Controls.ToggleButton;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Button = System.Windows.Controls.Button;
using ToggleButton = CrissCross.WPF.UI.Controls.ToggleButton;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the drop-down behaviour of <c>SplitButton</c>.</summary>
public sealed partial class SplitButtonPropertyTests
{
    /// <summary>Verifies the drop-down state follows only the menu currently assigned.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Flyout_OnlyTheCurrentMenuCounts()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Array[1, 4].Sample(
                static menus =>
                {
                    using var button = new ProbeSplitButton();
                    List<ContextMenu> assigned = [];
                    foreach (var isMenu in menus)
                    {
                        var menu = new ContextMenu();
                        button.Flyout = isMenu ? menu : new object();
                        assigned.Add(menu);
                    }

                    for (var i = 0; i < assigned.Count; i++)
                    {
                        button.IsDropDownOpen = false;
                        assigned[i].RaiseEvent(new(ContextMenu.OpenedEvent));
                        var current = i == assigned.Count - 1 && menus[i];
                        if (button.IsDropDownOpen != current)
                        {
                            return false;
                        }

                        assigned[i].RaiseEvent(new(ContextMenu.ClosedEvent));
                        if (button.IsDropDownOpen)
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

    /// <summary>Verifies the arrow opens the menu under the button until the template is released.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Toggle_OpensTheMenuUntilReleased()
    {
        var root = new FrameworkElementFactory(typeof(ToggleButton)) { Name = nameof(ToggleButton) };
        var button = new ProbeSplitButton { Template = new(typeof(SplitButton)) { VisualTree = root } };
        _ = button.ApplyTemplate();
        button.OnApplyTemplate();
        var toggle = button.Toggle;
        toggle.RaiseEvent(new(ButtonBase.ClickEvent));
        var menu = new ContextMenu();
        button.Flyout = menu;
        toggle.RaiseEvent(new(ButtonBase.ClickEvent));
        var opened = menu.IsOpen && ReferenceEquals(menu.PlacementTarget, button)
            && menu.Placement == PlacementMode.Bottom;
        menu.IsOpen = false;
        button.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        toggle.RaiseEvent(new(ButtonBase.ClickEvent));
        var released = !menu.IsOpen;
        button.Release(false);
        button.Dispose();
        await Assert.That(opened && released).IsTrue();
    }

    /// <summary>Verifies a template without the arrow leaves the button usable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_WithoutTheArrow_CarriesOn()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var button = new SplitButton { Template = new(typeof(SplitButton)) { VisualTree = new(typeof(Button)) } };
            try
            {
                _ = button.ApplyTemplate();
                button.OnApplyTemplate();
                return true;
            }
            finally
            {
                button.Dispose();
                button.Dispose();
            }
        }
    }

    /// <summary>A template with a plain WPF toggle button opens the menu.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_OpensTheMenuFromAPlainToggleButton()
    {
        var toggle = new FrameworkElementFactory(typeof(System.Windows.Controls.Primitives.ToggleButton), nameof(ToggleButton));
        using var button = new SplitButton { Template = new(typeof(SplitButton)) { VisualTree = toggle } };
        var menu = new ContextMenu();
        button.Flyout = menu;
        _ = button.ApplyTemplate();
        var part = (System.Windows.Controls.Primitives.ToggleButton)button.Template.FindName(nameof(ToggleButton), button);
        part.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        var opened = menu.IsOpen;
        menu.IsOpen = false;
        await Assert.That(opened).IsTrue();
    }

    /// <summary>A subclass can give the button its arrow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SplitButtonToggleButton_CanBeSetByASubclass()
    {
        using var button = new ProbeSplitButton();
        await Assert.That(button.KeepsASetArrow()).IsTrue();
    }

    /// <summary>A split button that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbeSplitButton: {IsDropDownOpen}")]
    private sealed class ProbeSplitButton : SplitButton
    {
        /// <summary>Gets the arrow from the template.</summary>
        internal ToggleButton Toggle => SplitButtonToggleButton;

        /// <summary>Gets a value indicating whether an arrow a subclass gives the button is kept.</summary>
        /// <returns>Whether the arrow is read back.</returns>
        internal bool KeepsASetArrow()
        {
            var arrow = new ToggleButton();
            SplitButtonToggleButton = arrow;
            return ReferenceEquals(SplitButtonToggleButton, arrow);
        }

        /// <summary>Releases the button.</summary>
        /// <param name="disposing">True to release managed resources.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);
    }
}
