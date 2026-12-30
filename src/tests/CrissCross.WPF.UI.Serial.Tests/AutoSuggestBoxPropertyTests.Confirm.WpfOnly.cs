// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks what confirming a suggestion reports after the user has chosen and typed.</summary>
public sealed partial class AutoSuggestBoxPropertyTests
{
    /// <summary>The number of kinds of step: choose, type, press enter and release the mouse.</summary>
    private const int StepKinds = 4;

    /// <summary>The kind of step that presses enter.</summary>
    private const int EnterStep = 2;

    /// <summary>The longest run of steps tried.</summary>
    private const int LongestSteps = 8;

    /// <summary>The number of runs of steps tried.</summary>
    private const int StepCases = 150;

    /// <summary>The suggestions the box starts with.</summary>
    private static readonly string[] Fruits = ["apple", "banana", "cherry"];

    /// <summary>What the user may type.</summary>
    private static readonly string[] Words = [string.Empty, "an", "ban", "apple", "cherry", "zz"];

    /// <summary>Verifies Enter and a mouse release report a choice only while it still stands.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>
    /// The last choice stands while the text is still what it was when it was made and the item is still listed.
    /// </remarks>
    [Test]
    public async Task Confirming_ReportsOnlyAStandingChoice()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var steps = Gen.Select(Gen.Int[0, StepKinds - 1], Gen.Int[0, Words.Length - 1], Drawn.Of<int, int>).Array[1, LongestSteps];
            Gen.Select(Gen.Bool, steps, Drawn.Of<bool, Drawn<int, int>[]>).Sample(
                static drawn => RunSteps(drawn.First, drawn.Second),
                iter: StepCases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies typing something else after a choice keeps what was typed when Enter is pressed.</summary>
    /// <param name="release">Whether the mouse is released in place of pressing Enter.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Confirming_AfterTypingSomethingElse_KeepsTheTypedText(bool release)
    {
        Drawn<string, object?, string, bool> seen = default;
        var box = FruitBox(true);
        box.Choices.SelectedIndex = 0;
        var chosen = box.Input.Text;
        box.Input.Text = "ban";
        object? reported = null;
        box.SuggestionChosen += (_, args) => reported = args.SelectedItem;

        Confirm(box, release);
        seen = Drawn.Of(chosen, reported, box.Input.Text, box.IsSuggestionListOpen);

        using (Assert.Multiple())
        {
            await Assert.That(seen.First).IsEqualTo("apple");
            await Assert.That(seen.Second).IsNull();
            await Assert.That(seen.Third).IsEqualTo("ban");
            await Assert.That(seen.Fourth).IsFalse();
        }
    }

    /// <summary>Makes a box whose list shows the box's own, filtered, items.</summary>
    /// <param name="updates">Whether choosing writes into the text box.</param>
    /// <returns>The box.</returns>
    private static ExposedAutoSuggestBox FruitBox(bool updates)
    {
        var box = ExposedAutoSuggestBox.Templated();
        box.UpdateTextOnSelect = updates;
        box.OriginalItemsSource = Fruits;
        box.ItemsSource = Fruits;
        _ = BindingOperations.SetBinding(
            box.Choices,
            ItemsControl.ItemsSourceProperty,
            new Binding(nameof(box.ItemsSource)) { Source = box });
        return box;
    }

    /// <summary>Confirms on the list, by key or by mouse.</summary>
    /// <param name="box">The box.</param>
    /// <param name="release">Whether the mouse is released in place of pressing Enter.</param>
    private static void Confirm(ExposedAutoSuggestBox box, bool release)
    {
        if (!release)
        {
            Press(box.Choices, Key.Enter);
            return;
        }

        box.Choices.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseLeftButtonUpEvent });
    }

    /// <summary>Takes steps on a box and on a model of it, comparing them after each.</summary>
    /// <param name="updates">Whether choosing writes into the text box.</param>
    /// <param name="run">The steps, each a kind and a number.</param>
    /// <exception cref="InvalidOperationException">The box differs from the model.</exception>
    private static void RunSteps(bool updates, Drawn<int, int>[] run)
    {
        var box = FruitBox(updates);
        box.IsSuggestionListOpen = true;
        object? reported = null;
        box.SuggestionChosen += (_, args) => reported = args.SelectedItem;
        SuggestionModel model = new(updates);
        foreach (var (kind, number) in run)
        {
            reported = null;
            object? expected;
            if (kind == 0)
            {
                expected = model.Choose(number);
                if (model.Shown.Length > 0)
                {
                    box.Choices.SelectedIndex = number % model.Shown.Length;
                }
            }
            else if (kind == 1)
            {
                expected = model.Type(Words[number]);
                box.Input.Text = Words[number];
            }
            else
            {
                var release = kind != EnterStep;
                expected = model.Confirm(release);
                Confirm(box, release);
            }

            if (!Equals(reported, expected) || box.Input.Text != model.Text)
            {
                throw new InvalidOperationException(
                    $"Step ({kind},{number}) reported '{reported}' with text '{box.Input.Text}', not '{expected}' with '{model.Text}'.");
            }
        }
    }

    /// <summary>What the box should hold.</summary>
    /// <param name="updates">Whether choosing writes into the text box.</param>
    private sealed class SuggestionModel(bool updates)
    {
        /// <summary>The selected suggestion.</summary>
        private string? _selected;

        /// <summary>The last suggestion chosen.</summary>
        private string? _last;

        /// <summary>The text as that choice left it.</summary>
        private string _lastText = string.Empty;

        /// <summary>Gets the text in the box.</summary>
        internal string Text { get; private set; } = string.Empty;

        /// <summary>Gets the suggestions listed.</summary>
        internal string[] Shown { get; private set; } = Fruits;

        /// <summary>Selects a listed suggestion.</summary>
        /// <param name="number">Picks the suggestion.</param>
        /// <returns>The suggestion reported, if any.</returns>
        internal string? Choose(int number)
        {
            if (Shown.Length == 0 || Shown[number % Shown.Length] == _selected)
            {
                return null;
            }

            _selected = Shown[number % Shown.Length];
            return Take(_selected);
        }

        /// <summary>Types into the text box.</summary>
        /// <param name="word">What is typed.</param>
        /// <returns>Nothing is reported.</returns>
        internal string? Type(string word)
        {
            if (word != Text)
            {
                Text = word;
                _selected = null;
                Shown = Array.FindAll(Fruits, fruit => fruit.Contains(word, StringComparison.OrdinalIgnoreCase));
            }

            return null;
        }

        /// <summary>Presses Enter on the list or releases the mouse over it.</summary>
        /// <param name="release">Whether the mouse is released.</param>
        /// <returns>The suggestion reported, if any.</returns>
        internal string? Confirm(bool release)
        {
            if (release && _selected is not null)
            {
                return null;
            }

            var standing = _last is not null && Text == _lastText && Array.IndexOf(Shown, _last) >= 0 ? _last : null;
            var confirmed = _selected ?? standing;
            return confirmed is null ? null : Take(confirmed);
        }

        /// <summary>Records a choice and writes it into the box.</summary>
        /// <param name="item">The suggestion.</param>
        /// <returns>What was recorded.</returns>
        private string Take(string item)
        {
            if (updates && Text != item)
            {
                // Writing into the box clears the list selection.
                Text = item;
                _selected = null;
            }

            _last = item;
            _lastText = Text;
            return item;
        }
    }
}
