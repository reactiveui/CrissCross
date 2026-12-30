// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks what keys, the mouse, focus and the window do to the suggestion list.</summary>
public sealed partial class AutoSuggestBoxPropertyTests
{
    /// <summary>The number of key presses tried.</summary>
    private const int KeyCases = 50;

    /// <summary>The width of the window.</summary>
    private const double WindowWidth = 300D;

    /// <summary>The height of the window.</summary>
    private const double WindowHeight = 200D;

    /// <summary>Where the window moves first.</summary>
    private const double FirstMove = 20D;

    /// <summary>Where the window moves with the list closed.</summary>
    private const double SecondMove = 30D;

    /// <summary>Where the window moves once the box has let go.</summary>
    private const double LastMove = 40D;

    /// <summary>Verifies Escape closes, Enter closes and submits or chooses, and other keys change nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Keys_CloseSubmitAndChoose()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var keys = Gen.OneOf(Gen.Const(Key.Escape), Gen.Const(Key.Enter), Gen.Const(Key.Down), Gen.Const(Key.A));
            Gen.Select(keys, Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (key, onList, open, chose, updates) =>
                {
                    const string Item = "item";
                    var box = ExposedAutoSuggestBox.Templated();
                    box.Choices.ItemsSource = SingleSuggestion;
                    box.UpdateTextOnSelect = updates;
                    box.Input.Text = Item;
                    box.Choices.SelectedIndex = chose ? 0 : -1;
                    box.IsSuggestionListOpen = open;
                    string? query = null;
                    object? chosen = null;
                    box.QuerySubmitted += (_, args) => query = args.QueryText;
                    box.SuggestionChosen += (_, args) =>
                    {
                        chosen = args.SelectedItem;
                    };

                    Press(onList ? box.Choices : box.Input, key);

                    var closes = key == Key.Enter || (!onList && key == Key.Escape);
                    var chooses = chose && onList && key == Key.Enter;
                    var text = chose && updates ? SingleSuggestion[0] : Item;
                    return box.IsSuggestionListOpen == (open && !closes)
                        && query == (!onList && key == Key.Enter ? text : null)
                        && Equals(chosen, chooses ? SingleSuggestion[0] : null)
                        && box.Input.Text == text;
                },
                iter: KeyCases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies releasing the mouse after the list cleared its selection closes it and repeats the last choice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseRelease_RepeatsTheLastChoice()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (chose, cleared, updates) =>
                {
                    var box = ExposedAutoSuggestBox.Templated();
                    box.Choices.ItemsSource = SingleSuggestion;
                    box.UpdateTextOnSelect = updates;
                    box.Choices.SelectedIndex = chose ? 0 : -1;
                    if (cleared)
                    {
                        box.Choices.SelectedIndex = -1;
                    }

                    box.IsSuggestionListOpen = true;
                    var choices = 0;
                    box.SuggestionChosen += (_, _) => choices++;
                    box.Choices.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseLeftButtonUpEvent });

                    // Writing the choice into the box clears the list selection, so does clearing it by hand.
                    var empty = cleared || !chose || updates;
                    return box.IsSuggestionListOpen == !empty && choices == (empty && chose ? 1 : 0);
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies focus leaving closes the list, unless it moves to the list or to one of its items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusLeaving_ClosesTheList()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (onList, stays) =>
                {
                    var box = ExposedAutoSuggestBox.Templated();
                    UIElement source = onList ? box.Choices : box.Input;
                    IInputElement? next = null;
                    if (stays)
                    {
                        next = onList ? new System.Windows.Controls.ListViewItem() : box.Choices;
                    }

                    box.IsSuggestionListOpen = true;
                    source.RaiseEvent(new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice, 0, source, next) { RoutedEvent = Keyboard.LostKeyboardFocusEvent });
                    return box.IsSuggestionListOpen == stays;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies moving the window closes the list, until the box lets go of the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowMoves_CloseTheList()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var box = ExposedAutoSuggestBox.Templated();
            var window = new Window { Content = box, Width = WindowWidth, Height = WindowHeight, Left = 0, Top = 0 };
            window.Show();
            try
            {
                box.ExposedAcquire();
                box.IsSuggestionListOpen = true;
                window.Left = FirstMove;
                var closed = !box.IsSuggestionListOpen;

                // A move with the list closed changes nothing.
                window.Left = SecondMove;
                box.ExposedRelease();
                box.IsSuggestionListOpen = true;
                window.Left = LastMove;
                return closed && box.IsSuggestionListOpen;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies enter after choosing from the list keeps that choice and its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Enter_AfterChoosing_RepeatsTheChoice()
    {
        Drawn<object?, object?, string, bool> seen = default;
        var box = ExposedAutoSuggestBox.Templated();
        box.Choices.ItemsSource = SingleSuggestion;
        box.Choices.SelectedIndex = 0;
        box.IsSuggestionListOpen = true;
        object? chosen = null;
        box.SuggestionChosen += (_, args) => chosen = args.SelectedItem;

        Press(box.Choices, Key.Enter);
        seen = Drawn.Of<object?, object?, string, bool>(box.Choices.SelectedItem, chosen, box.Input.Text, box.IsSuggestionListOpen);

        using (Assert.Multiple())
        {
            await Assert.That(seen.First).IsNull().Because("writing the choice into the box clears the selection");
            await Assert.That(seen.Second).IsEqualTo(SingleSuggestion[0]);
            await Assert.That(seen.Third).IsEqualTo(SingleSuggestion[0]);
            await Assert.That(seen.Fourth).IsFalse();
        }
    }

    /// <summary>Verifies the Down key moves focus into an open list and leaves focus alone when the list is closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Down_FocusesOnlyAnOpenList()
    {
        await Assert.That(Holds(true)).IsTrue();
        await Assert.That(Holds(false)).IsFalse();

        static bool Holds(bool open)
        {
            var box = ExposedAutoSuggestBox.Templated();
            var window = new Window { Content = box, Width = WindowWidth, Height = WindowHeight, Left = 0, Top = 0 };
            window.Show();
            try
            {
                box.IsSuggestionListOpen = open;

                // The key comes from the box's own window: making another window would close the list first.
                var source = PresentationSource.FromVisual(window)!;
                box.Input.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.Down) { RoutedEvent = Keyboard.PreviewKeyDownEvent });
                return ReferenceEquals(FocusManager.GetFocusedElement(window), box.Choices);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Presses a key on an element.</summary>
    /// <param name="element">The element.</param>
    /// <param name="key">The key.</param>
    private static void Press(UIElement element, Key key)
    {
        // Key arguments need a source, and a box that is not shown has none of its own.
        using var source = new HwndSource(new HwndSourceParameters(nameof(Press)));
        element.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, key) { RoutedEvent = Keyboard.PreviewKeyDownEvent });
    }
}
