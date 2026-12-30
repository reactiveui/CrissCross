// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>AutoSuggestBox</c> with templates that leave parts out, and with named items.</summary>
public sealed partial class AutoSuggestBoxPropertyTests
{
    /// <summary>A template without a list still takes typing and the Down key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithoutAList_TypingAndDownStillWork()
    {
        var box = ExposedAutoSuggestBox.Templated(true, false);
        box.Input.Text = "typed";
        box.IsSuggestionListOpen = true;
        Press(box.Input, Key.Down);
        await Assert.That(box.IsSuggestionListOpen).IsTrue();
    }

    /// <summary>A template without a text box still reports and repeats a choice made in the list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithoutATextBox_AChoiceIsReportedAndRepeated()
    {
        var box = ExposedAutoSuggestBox.Templated(false, true);
        box.Choices.ItemsSource = SingleSuggestion;
        var choices = 0;
        box.SuggestionChosen += (_, _) => choices++;
        box.Text = "ignored";
        box.Choices.SelectedIndex = 0;
        box.Choices.SelectedIndex = -1;
        box.Choices.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseLeftButtonUpEvent });
        await Assert.That(choices).IsEqualTo(1 + 1);
    }

    /// <summary>Setting the text the box already shows changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_AlreadyShownIsNotWrittenAgain()
    {
        var box = ExposedAutoSuggestBox.Templated();
        box.Input.Text = "same";
        var changes = 0;
        box.TextChanged += (_, _) => changes++;
        box.Text = "same";
        await Assert.That(changes).IsEqualTo(0);
    }

    /// <summary>A part asked for by name must be in the template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetTemplateChild_ThrowsForAPartThatIsMissing()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            try
            {
                _ = ExposedAutoSuggestBox.Templated(false, true).Input;
                return false;
            }
            catch (ArgumentNullException)
            {
                return true;
            }
        }
    }

    /// <summary>Items are shown and filtered by the member named, and by their own text when it gives none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayMemberPath_NamesTheTextOfAnItem()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            string[] paths = [string.Empty, nameof(Named.Name), nameof(Named.Number), "Absent"];
            Gen.Int[0, paths.Length - 1].Sample(
                index =>
                {
                    var path = paths[index];
                    const int Second = 2;
                    Named[] items = [new("alpha", 1), new("beta", Second)];
                    var box = ExposedAutoSuggestBox.Templated();
                    box.OriginalItemsSource = items;
                    box.DisplayMemberPath = path;
                    box.ExposedTextChanged(AutoSuggestionBoxTextChangeReason.UserInput, "alpha");
                    var shown = (IList)box.ItemsSource;

                    // Only the name or the record's own text holds the word; a member that is not text falls back to the latter.
                    var matches = shown.Count == 1 && Equals(shown[0], items[0]);
                    box.ExposedChoose(items[0]);
                    var expected = path == nameof(Named.Name) ? items[0].Name : items[0].ToString();
                    return matches && box.Input.Text == expected;
                },
                iter: KeyCases,
                threads: 1);
            return true;
        }
    }

    /// <summary>A template with a plain WPF text box and list view is wired up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_WiresPlainTextBoxAndListView()
    {
        const string Typed = "typed";
        var root = new FrameworkElementFactory(typeof(System.Windows.Controls.Grid));
        root.AppendChild(new(typeof(System.Windows.Controls.TextBox), "PART_TextBox"));
        root.AppendChild(new(typeof(System.Windows.Controls.ListView), "PART_SuggestionsList"));
        var box = new AutoSuggestBox { Template = new(typeof(AutoSuggestBox)) { VisualTree = root } };
        _ = box.ApplyTemplate();
        var chosen = 0;
        box.SuggestionChosen += (_, _) => chosen++;
        var list = (System.Windows.Controls.ListView)box.Template.FindName("PART_SuggestionsList", box);
        _ = list.Items.Add(Typed);
        list.SelectedIndex = 0;
        box.Text = Typed;
        await Assert.That(chosen).IsEqualTo(1);
        await Assert.That(((System.Windows.Controls.TextBox)box.Template.FindName("PART_TextBox", box)).Text).IsEqualTo(Typed);
    }

    /// <summary>A derived box that reports a choice of nothing empties the text box.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnSuggestionChosen_WithNothing_EmptiesTheTextBox()
    {
        const string InputPart = "PART_TextBox";
        var root = new FrameworkElementFactory(typeof(System.Windows.Controls.Grid));
        root.AppendChild(new(typeof(System.Windows.Controls.TextBox), InputPart));
        var box = new ChoosesNothing { Template = new(typeof(AutoSuggestBox)) { VisualTree = root } };
        _ = box.ApplyTemplate();
        var input = (System.Windows.Controls.TextBox)box.Template.FindName(InputPart, box);
        input.Text = "typed";
        box.ChooseNothing();
        await Assert.That(input.Text.Length == 0).IsTrue();
    }

    /// <summary>A box that reports a choice without a suggestion.</summary>
    private sealed class ChoosesNothing : AutoSuggestBox
    {
        /// <summary>Reports a choice of nothing, as code without nullable annotations can.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void ChooseNothing() => OnSuggestionChosen(null!);
    }

    /// <summary>An item with a name and a number.</summary>
    /// <param name="Name">The name.</param>
    /// <param name="Number">The number.</param>
    private sealed record Named(string Name, int Number);
}
