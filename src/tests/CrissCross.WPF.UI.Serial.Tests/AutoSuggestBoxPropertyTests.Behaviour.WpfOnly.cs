// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks filtering, selection and the events of <c>AutoSuggestBox</c>.</summary>
public sealed partial class AutoSuggestBoxPropertyTests
{
    /// <summary>The number of generated cases that each build a box.</summary>
    private const int Cases = 25;

    /// <summary>The letters suggestions and queries are made of.</summary>
    private const string Letters = "abAB ";

    /// <summary>A list holding one suggestion.</summary>
    private static readonly string[] SingleSuggestion = ["a"];

    /// <summary>Verifies typing keeps the suggestions containing every word, without regard to case.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Typing_FiltersTheSuggestions()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var text = Gen.Char[Letters].Array[0, 4].Select(static letters => new string(letters));
            Gen.Select(text.Array[0, 6], text, Drawn.Of).Sample(
                static (items, typed) =>
                {
                    var box = ExposedAutoSuggestBox.Templated();
                    box.OriginalItemsSource = items;
                    box.Input.Text = "x";
                    box.Input.Text = typed;
                    var words = typed.Split(' ');
                    List<string> expected = [];
                    foreach (var item in items)
                    {
                        if (Array.TrueForAll(words, word => item.Contains(word, StringComparison.OrdinalIgnoreCase)))
                        {
                            expected.Add(item);
                        }
                    }

                    var shown = new List<object?>();
                    foreach (var item in box.ItemsSource)
                    {
                        shown.Add(item);
                    }

                    if (shown.Count != expected.Count || !box.IsSuggestionListOpen)
                    {
                        return false;
                    }

                    for (var i = 0; i < expected.Count; i++)
                    {
                        if (!Equals(shown[i], expected[i]))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies typing works over suggestions that are null or have no text, and leaves them out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Typing_PassesOverSuggestionsWithoutText()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var box = ExposedAutoSuggestBox.Templated();

            // Focus moving from the list to one of its items leaves the suggestions open.
            box.ExposedAcquire();
            box.IsSuggestionListOpen = true;
            box.Choices.RaiseEvent(new System.Windows.Input.KeyboardFocusChangedEventArgs(
                System.Windows.Input.Keyboard.PrimaryDevice,
                0,
                box.Choices,
                new System.Windows.Controls.ListViewItem())
            { RoutedEvent = System.Windows.Input.Keyboard.LostKeyboardFocusEvent });
            if (!box.IsSuggestionListOpen)
            {
                return false;
            }

            box.OriginalItemsSource = new object?[] { null, new NamelessSuggestion(), "ab" };
            box.Input.Text = "a";
            var shown = new List<object?>();
            foreach (var item in box.ItemsSource)
            {
                shown.Add(item);
            }

            return shown.Count == 1 && Equals(shown[0], "ab");
        }
    }

    /// <summary>Verifies text set in code reaches the text box and is not treated as typing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_SetInCode_IsReportedAsProgrammatic() =>
        await Assert.That(await UiProperty.Sample(
            static () => ExposedAutoSuggestBox.Templated(),
            Gen.String[Gen.Char.AlphaNumeric, 1, 10],
            static (box, text) =>
            {
                box.Text = string.Empty;
                List<AutoSuggestionBoxTextChangeReason> reasons = [];
                EventHandler<AutoSuggestBoxTextChangedEventArgs> handler = (_, args) =>
                {
                    if (args.Text == text && args.RoutedEvent == AutoSuggestBox.TextChangedEvent)
                    {
                        reasons.Add(args.Reason);
                    }
                };
                box.TextChanged += handler;
                box.Text = text;
                box.TextChanged -= handler;
                return box.Input.Text == text && reasons.Count == 1
                    && reasons[0] == AutoSuggestionBoxTextChangeReason.ProgrammaticChange;
            })).IsTrue();

    /// <summary>Verifies picking a suggestion reports it, and fills the text only when asked to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Selection_ReportsTheSuggestion()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 10], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (item, update, handled) =>
                {
                    var box = ExposedAutoSuggestBox.Templated();
                    box.UpdateTextOnSelect = update;
                    object? chosen = null;
                    EventHandler<AutoSuggestBoxSuggestionChosenEventArgs> handler = (_, args) =>
                    {
                        chosen = args.RoutedEvent == AutoSuggestBox.SuggestionChosenEvent ? args.SelectedItem : null;
                        args.Handled = handled;
                    };
                    box.SuggestionChosen += handler;
                    box.Choices.ItemsSource = new[] { item };
                    box.Choices.SelectedItem = item;
                    var selected = ReferenceEquals(chosen, item)
                        && box.Input.Text == (update && !handled ? item : string.Empty);
                    box.SuggestionChosen -= handler;
                    chosen = null;
                    box.ExposedChoose(item);
                    return selected && chosen is null;
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies submitted queries are reported, released parts are ignored and unused parts do not matter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Release_StopsListeningToTheParts()
    {
        var box = ExposedAutoSuggestBox.Templated();
        var queries = 0;
        var changes = 0;
        EventHandler<AutoSuggestBoxQuerySubmittedEventArgs> query = (_, args) =>
            queries += args.QueryText == "q" && args.RoutedEvent == AutoSuggestBox.QuerySubmittedEvent ? 1 : 0;
        box.QuerySubmitted += query;
        box.TextChanged += (_, args) => changes += args.Reason == AutoSuggestionBoxTextChangeReason.UserInput ? 1 : 0;
        box.ExposedQuery("q");
        box.QuerySubmitted -= query;
        box.ExposedQuery("q");
        box.OriginalItemsSource = SingleSuggestion;
        box.ExposedRelease();
        box.Input.Text = "a";
        var released = changes;
        box.ExposedAcquire();
        box.Input.Text = "ab";
        box.ExposedTextChanged(AutoSuggestionBoxTextChangeReason.UserInput, string.Empty);
        box.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        box.RaiseEvent(new(FrameworkElement.LoadedEvent));
        _ = box.Focus();
        var bare = new ExposedAutoSuggestBox();
        bare.ExposedAcquire();
        bare.ExposedRelease();
        const int Typed = 2;
        await Assert.That(queries).IsEqualTo(1);
        await Assert.That(released).IsEqualTo(0);
        await Assert.That(changes).IsEqualTo(Typed);
        await Assert.That(bare.Focus()).IsFalse();
        await Assert.That(box.FocusCommand.CanExecute(null)).IsTrue();
    }

    /// <summary>Verifies filling the text from a picked suggestion is reported as that choice, not as typing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Selection_ReportsTheTextChangeAsChosen() =>
        await Assert.That(await UiProperty.Sample(
            static () => ExposedAutoSuggestBox.Templated(),
            Gen.String[Gen.Char.AlphaNumeric, 1, 10],
            static (box, item) =>
            {
                box.Text = string.Empty;
                box.UpdateTextOnSelect = true;
                List<AutoSuggestionBoxTextChangeReason> reasons = [];
                EventHandler<AutoSuggestBoxTextChangedEventArgs> handler = (_, args) => reasons.Add(args.Reason);
                box.TextChanged += handler;
                box.Choices.ItemsSource = new[] { item };
                box.Choices.SelectedItem = item;
                box.TextChanged -= handler;
                return reasons.Count == 1 && reasons[0] == AutoSuggestionBoxTextChangeReason.SuggestionChosen;
            })).IsTrue();
}
