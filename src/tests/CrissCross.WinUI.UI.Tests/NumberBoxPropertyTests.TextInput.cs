// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the placeholder and the clear button of a box that does not have the focus.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>The state that shows the placeholder.</summary>
    private const string PlaceholderVisible = "PlaceholderVisible";

    /// <summary>The state that hides the placeholder.</summary>
    private const string PlaceholderCollapsed = "PlaceholderCollapsed";

    /// <summary>The state that shows the clear button.</summary>
    private const string ButtonVisible = "ClearButtonVisible";

    /// <summary>The state that hides the clear button.</summary>
    private const string ButtonCollapsed = "ClearButtonCollapsed";

    /// <summary>The number of step sequences. Each one lays out a new box and waits for its states.</summary>
    private const int Sequences = 10;

    /// <summary>The number of things a step does.</summary>
    private const int Actions = 9;

    /// <summary>The placeholder follows the text and its setting, and the clear button follows its conditions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentPlaceholderEnabledAndShowClearButtonAndHideClearButtonAndRevealClearButtonAndTemplateButtonCommand_FollowTheSettings()
    {
        var steps = Gen.Select(Gen.Int[0, Actions - 1], Gen.Bool, static (action, on) => new NumberBoxStep(action, on)).Array[1, 12];
        List<NumberBoxStep[]> sequences = [];
        steps.Sample(sequences.Add, iter: Sequences, threads: 1);
        var failure = string.Empty;
        var panel = new Microsoft.UI.Xaml.Controls.Grid();

        await TestWindow.Show(panel, async () =>
        {
            foreach (var sequence in sequences)
            {
                var box = new TextInputProbe();
                panel.Children.Clear();
                _ = ShownSamples.Place(panel, box);
                for (var index = 0; index < sequence.Length && failure.Length == 0; index++)
                {
                    var found = await Check(box, sequence[index]);
                    if (found.Length > 0)
                    {
                        // The steps so far are what it takes to see the failure again.
                        failure = $"{found} after {string.Join(' ', sequence[..(index + 1)])}";
                    }
                }
            }
        });

        await Assert.That(failure).IsEqualTo(string.Empty);
    }

    /// <summary>Takes a step and describes what does not hold after it.</summary>
    /// <param name="box">The box.</param>
    /// <param name="step">The step.</param>
    /// <returns>The description, or nothing.</returns>
    private static async Task<string> Check(TextInputProbe box, NumberBoxStep step)
    {
        var shownBefore = box.ShowClearButton;
        var hidden = box.ClearButtonEnabled && shownBefore;
        box.Apply(step);
        var placeholder = box.PlaceholderEnabled && box.Text.Length == 0;
        var expectedShown = ExpectedShown(step, shownBefore, hidden);
        var holds = HoldsFlags(box, placeholder, expectedShown);
        var expectedPlaceholder = placeholder ? PlaceholderVisible : PlaceholderCollapsed;
        var expectedButton = IsButtonVisible(box) ? ButtonVisible : ButtonCollapsed;

        // WinUI reports a change of IsEnabled after the code that made it has returned.
        var statesHold = await TestWindow.WaitUntil(() =>
            ShownSamples.State(box, PlaceholderVisible, PlaceholderCollapsed) == expectedPlaceholder
            && ShownSamples.State(box, ButtonVisible, ButtonCollapsed) == expectedButton);
        return holds && statesHold
            ? string.Empty
            : $"{ShownSamples.State(box, PlaceholderVisible, PlaceholderCollapsed)} {ShownSamples.State(box, ButtonVisible, ButtonCollapsed)} {holds}";
    }

    /// <summary>Tells whether the clear button can be seen.</summary>
    /// <param name="box">The box.</param>
    /// <returns>True when it is asked for, in use, and the box takes input.</returns>
    private static bool IsButtonVisible(TextInputProbe box) =>
        box.ShowClearButton && box.ClearButtonEnabled && !box.IsReadOnly && box.IsEnabled;

    /// <summary>Gives whether the clear button is asked for after a step.</summary>
    /// <param name="step">The step.</param>
    /// <param name="before">Whether it was asked for before.</param>
    /// <param name="hidden">Whether hiding takes it away.</param>
    /// <returns>True when it is asked for.</returns>
    private static bool ExpectedShown(NumberBoxStep step, bool before, bool hidden) => step.Action switch
    {
        NumberBoxStep.Request => step.On,
        NumberBoxStep.Hide => before && !hidden,
        _ => before,
    };

    /// <summary>Compares the two flags and their dependency properties.</summary>
    /// <param name="box">The box.</param>
    /// <param name="placeholder">Whether the placeholder should show.</param>
    /// <param name="shown">Whether the clear button is asked for.</param>
    /// <returns>True when all agree.</returns>
    private static bool HoldsFlags(TextInputProbe box, bool placeholder, bool shown) =>
        box.CurrentPlaceholderEnabled == placeholder
        && box.ShowClearButton == shown
        && (bool)box.GetValue(NumberBox.CurrentPlaceholderEnabledProperty) == placeholder
        && (bool)box.GetValue(NumberBox.ShowClearButtonProperty) == shown;

    /// <summary>A step on the text input members.</summary>
    /// <param name="Action">What is done.</param>
    /// <param name="On">The value of a setting.</param>
    private readonly record struct NumberBoxStep(int Action, bool On)
    {
        /// <summary>Asks for the clear button.</summary>
        internal const int Request = 0;

        /// <summary>Hides the clear button.</summary>
        internal const int Hide = 1;

        /// <summary>The <c>Reveal</c> step.</summary>
        internal const int Reveal = 2;

        /// <summary>The <c>Type</c> step.</summary>
        internal const int Type = 3;

        /// <summary>The <c>UsePlaceholder</c> step.</summary>
        internal const int UsePlaceholder = 4;

        /// <summary>The <c>UseClearButton</c> step.</summary>
        internal const int UseClearButton = 5;

        /// <summary>The <c>ReadOnly</c> step.</summary>
        internal const int ReadOnly = 6;

        /// <summary>The <c>Enable</c> step.</summary>
        internal const int Enable = 7;
    }

    /// <summary>Reaches the protected members.</summary>
    private sealed class TextInputProbe : NumberBox
    {
        /// <summary>Initializes a new instance of the <see cref="TextInputProbe"/> class with the states alone.</summary>
        internal TextInputProbe()
        {
            // The window gives the focus to its first tab stop, and the focused box keeps its clear button.
            IsTabStop = false;
            Template = StateTemplate.Of("PlaceholderVisible PlaceholderCollapsed", "ClearButtonVisible ClearButtonCollapsed");
        }

        /// <summary>Applies one step.</summary>
        /// <param name="step">The step.</param>
        internal void Apply(NumberBoxStep step)
        {
            switch (step.Action)
            {
                case NumberBoxStep.Request:
                {
                    ShowClearButton = step.On;
                    break;
                }

                case NumberBoxStep.Hide:
                {
                    HideClearButton();
                    break;
                }

                case NumberBoxStep.Reveal:
                {
                    RevealClearButton();
                    break;
                }

                case NumberBoxStep.Type:
                {
                    Text = step.On ? "12" : string.Empty;
                    break;
                }

                case NumberBoxStep.UsePlaceholder:
                {
                    PlaceholderEnabled = step.On;
                    break;
                }

                case NumberBoxStep.UseClearButton:
                {
                    ClearButtonEnabled = step.On;
                    break;
                }

                case NumberBoxStep.ReadOnly:
                {
                    IsReadOnly = step.On;
                    break;
                }

                case NumberBoxStep.Enable:
                {
                    IsEnabled = step.On;
                    break;
                }

                default:
                {
                    ((System.Windows.Input.ICommand)TemplateButtonCommand).Execute("clear");
                    SetPlaceholderTextVisibility();
                    break;
                }
            }
        }
    }
}
