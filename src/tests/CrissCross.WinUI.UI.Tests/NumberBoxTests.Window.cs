// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Windows.System;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="NumberBox"/> while it is shown.</summary>
public sealed partial class NumberBoxTests
{
    /// <summary>The step of the arrow keys.</summary>
    private const double Small = 1D;

    /// <summary>The step of the page keys.</summary>
    private const double Large = 10D;

    /// <summary>The step keys change the value by their step, and Enter commits only a box that does not wrap.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Keys_StepOrCommit()
    {
        List<double?> steps = [];
        foreach (var key in (VirtualKey[])[VirtualKey.Up, VirtualKey.PageUp, VirtualKey.Down, VirtualKey.PageDown, VirtualKey.Enter])
        {
            steps.Add(NumberBox.GetKeyStep(key, Small, Large));
        }

        var commits = $"{NumberBox.IsCommitKey(VirtualKey.Enter, Microsoft.UI.Xaml.TextWrapping.NoWrap)} "
            + $"{NumberBox.IsCommitKey(VirtualKey.Enter, Microsoft.UI.Xaml.TextWrapping.Wrap)} "
            + $"{NumberBox.IsCommitKey(VirtualKey.A, Microsoft.UI.Xaml.TextWrapping.NoWrap)}";

        await Assert.That($"{string.Join(",", steps)}|{commits}").IsEqualTo("1,10,-1,-10,|True False False");
    }

    /// <summary>The buttons start from the typed number and change it by the small step.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Buttons_StepTheValue()
    {
        var seen = string.Empty;
        var box = new NumberBox { Text = "5", SmallChange = Small, LargeChange = Large };
        await TestWindow.Show(box, () =>
        {
            var fromText = box.Value;
            var changes = 0;
            box.ValueChanged += (_, _) => changes++;

            Run(box, "increment");
            Run(box, "increment");
            Run(box, "decrement");
            Run(box, "other");
            var stepped = box.Value;

            // Clearing empties the text. Like typed text, it becomes the value when the input is committed.
            Run(box, "clear");
            seen = $"{fromText} {stepped}|{box.Text.Length} {box.Value} {changes}";
        });

        await Assert.That(seen).IsEqualTo("5 6|0 6 3");
    }

    /// <summary>Arrow and page keys step the value and Enter commits typed text, unless the box is read-only.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures]
    public async Task HandleKey_StepsAndCommits()
    {
        var seen = string.Empty;
        var box = new NumberBox { Value = Large, SmallChange = Small, LargeChange = Large };
        await TestWindow.Show(box, () =>
        {
            NumberBox.HandleKey(box, VirtualKey.Up);
            var small = box.Value;
            NumberBox.HandleKey(box, VirtualKey.PageUp);
            var large = box.Value;
            box.Text = "3";
            NumberBox.HandleKey(box, VirtualKey.A);
            var waiting = box.Value;
            NumberBox.HandleKey(box, VirtualKey.Enter);
            var committed = box.Value;
            box.IsReadOnly = true;
            NumberBox.HandleKey(box, VirtualKey.Up);
            seen = $"{small} {large} {waiting} {committed} {box.Value}";
        });

        await Assert.That(seen).IsEqualTo("11 21 21 3 3");
    }

    /// <summary>Text that is no number is replaced or kept,as the validation mode says, when the value is checked.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task InvalidText_FollowsTheValidationMode()
    {
        var seen = string.Empty;
        var box = new NumberBox { Value = Large };
        var other = new Microsoft.UI.Xaml.Controls.Button();
        var panel = new Microsoft.UI.Xaml.Controls.StackPanel();
        panel.Children.Add(box);
        panel.Children.Add(other);
        await TestWindow.Show(panel, async () =>
        {
            await Commit(box, other, "letters");
            var replaced = box.Text;
            box.ValidationMode = NumberBoxValidationMode.Disabled;
            await Commit(box, other, "letters");
            var kept = box.Text;
            await Commit(box, other, " ");
            var empty = box.Value is null;
            var refused = false;
            try
            {
                box.NumberFormatter = null!;
            }
            catch (ArgumentException)
            {
                refused = true;
            }

            box.NumberFormatter = new ValidateNumberFormatter();
            box.Value = Small;
            box.NumberFormatter = new ValidateNumberFormatter();
            box.SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Inline;
            box.IsReadOnly = true;
            box.IsEnabled = false;
            seen = $"{replaced} {kept} {empty} {refused}";
        });

        await Assert.That(seen).IsEqualTo("10 letters True True");
    }

    /// <summary>Types into the box and moves the focus away, which commits the input.</summary>
    /// <param name="box">The box.</param>
    /// <param name="other">The control that takes the focus.</param>
    /// <param name="text">The typed text.</param>
    /// <returns>The completion of the input.</returns>
    private static async Task Commit(NumberBox box, Microsoft.UI.Xaml.Controls.Button other, string text)
    {
        _ = box.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
        _ = await TestWindow.WaitUntil(() => box.FocusState != Microsoft.UI.Xaml.FocusState.Unfocused);
        box.Text = text;

        // The event comes after the focus has moved. This handler runs after the one of the box.
        var lost = false;
        Microsoft.UI.Xaml.RoutedEventHandler handler = (_, _) => lost = true;
        box.LostFocus += handler;
        _ = other.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
        _ = await TestWindow.WaitUntil(() => lost);
        box.LostFocus -= handler;
    }

    /// <summary>Runs the command of the template buttons.</summary>
    /// <param name="box">The box.</param>
    /// <param name="parameter">The parameter.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Run(NumberBox box, string parameter) => ((ICommand)box.TemplateButtonCommand).Execute(parameter);
}
