// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Button = CrissCross.Reactive.WinUI.UI.Controls.Button;
using LibraryWindow = CrissCross.Reactive.WinUI.UI.Controls.Window;
using MessageBoxButton = CrissCross.Reactive.WinUI.UI.MessageBoxButton;
using MessageBoxResult = CrissCross.Reactive.WinUI.UI.MessageBoxResult;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Button = CrissCross.WinUI.UI.Controls.Button;
using LibraryWindow = CrissCross.WinUI.UI.Controls.Window;
using MessageBoxButton = CrissCross.WinUI.UI.MessageBoxButton;
using MessageBoxResult = CrissCross.WinUI.UI.MessageBoxResult;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="MessageBoxAsync"/> in a window, through the requests that view models send.</summary>
public sealed partial class MessageBoxAsyncPropertyTests
{
    /// <summary>The number of generated requests.</summary>
    private const int Cases = 15;

    /// <summary>The number of ways to answer with a command of the box.</summary>
    private const int CommandKinds = 3;

    /// <summary>Whatever buttons are asked for, the box shows them and answers with the pressed one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_AnswersTheChosenButtonForAnyRequest()
    {
        var seen = string.Empty;
        await Run(async (box, requester) =>
        {
            foreach (var (count, press, command, retemplate) in DrawCases())
            {
                        Retemplate(box, retemplate);
                        var labels = new string[count];
                        for (var i = 0; i < count; i++)
                        {
                            labels[i] = $"Choice {i}";
                        }

                        var custom = requester.MessageBoxShow(new CustomMessageBoxRequest { Title = "Pick", Buttons = labels });
                        _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible && box.Buttons.Count == count);
                        Button?[] slots =
                        [
                            box.CustomButton0, box.CustomButton1, box.CustomButton2, box.CustomButton3, box.CustomButton4,
                            box.CustomButton5, box.CustomButton6, box.CustomButton7, box.CustomButton8, box.CustomButton9,
                        ];
                        var shown = box.Buttons.Count == count;
                        for (var i = 0; shown && i < count; i++)
                        {
                            shown = (string)box.Buttons[i].Content == labels[i] && ReferenceEquals(box.Buttons[i], slots[i]);
                        }

                        Press(box.Buttons[press % count]);
                        var chosen = await custom == CustomMessageBoxResult.Custom0 + (press % count);
                        var standard = requester.MessageBoxShow("text", "Heading", MessageBoxButton.YesNoCancel);
                        _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible && box.Buttons.Count == CommandKinds);
                        var (run, expected) = command switch
                        {
                            0 => new CommandAndAnswer(box.CloseTrueCommand, MessageBoxResult.Yes),
                            1 => new CommandAndAnswer(box.CloseFalseCommand, MessageBoxResult.No),
                            _ => new CommandAndAnswer(box.CloseCommand, MessageBoxResult.Cancel),
                        };
                        var same = ReferenceEquals(box.YesButton.Command, box.CloseTrueCommand)
                            && ReferenceEquals(box.NoButton.Command, box.CloseFalseCommand)
                            && ReferenceEquals(box.CancelButton.Command, box.CloseCommand)
                            && ReferenceEquals(box.CloseButton.Command, box.CloseCommand)
                            && box.OkButton.Command.CanExecute(null);
                        run.Execute(null);
                        var answer = await standard;

                        // The first case that disagrees is kept, so that the failure names what differed.
                        if (shown && chosen && same && answer == expected && box.Visibility == Visibility.Collapsed)
                        {
                            continue;
                        }

                        seen = $"count {count} retemplate {retemplate}: shown {shown}, chosen {chosen}, same {same}, {answer} for {expected}, {box.Visibility}";
            }
        });

        await Assert.That(seen).IsEqualTo(string.Empty);
    }

    /// <summary>Each set of standard buttons answers with the result of the button that is pressed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MessageBoxShow_AnswersWithThePressedButton()
    {
        var seen = string.Empty;
        await Run(async (box, requester) =>
        {
            List<string> answers = [];
            ButtonsAndPress[] presses =
            [
                new(MessageBoxButton.OK, 0),
                new(MessageBoxButton.OKCancel, 1),
                new(MessageBoxButton.YesNo, 0),
                new(MessageBoxButton.YesNoCancel, 1),
            ];
            foreach (var (buttons, press) in presses)
            {
                var answer = requester.MessageBoxShow("[b]Text[/b]", "Title", buttons);
                _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
                var count = box.Buttons.Count;
                Press(box.Buttons[press]);
                answers.Add($"{count} {box.Title} {await answer} {box.Visibility}");
            }

            var plain = requester.MessageBoxShow("plain");
            var titled = requester.MessageBoxShow("titled", "Second");
            _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
            Press(box.OkButton);
            _ = await TestWindow.WaitUntil(() => box.Title == "Second" && box.Visibility == Visibility.Visible);
            Press(box.OkButton);
            answers.Add($"{await plain} {await titled}");
            answers.Add($"{box.CloseButton.Content} {box.NoButton.Content} {box.YesButton.Content} {box.CancelButton.Content}");
            box.CloseCommand.Execute(null);
            box.CloseTrueCommand.Execute(null);
            box.CloseFalseCommand.Execute(null);
            seen = string.Join("|", answers);
        });

        await Assert.That(seen).IsEqualTo(
            "1 Title OK Collapsed|2 Title Cancel Collapsed|2 Title Yes Collapsed|3 Title No Collapsed|OK OK|Close No Yes Cancel");
    }

    /// <summary>Custom buttons answer with their position, and the buttons after the tenth are left out.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MessageBoxShow_WithCustomButtons_AnswersWithThePosition()
    {
        var seen = string.Empty;
        await Run(async (box, requester) =>
        {
            var labels = new string[MessageBoxAsync.MaximumCustomButtons + 1];
            for (var i = 0; i < labels.Length; i++)
            {
                labels[i] = $"Choice {i}";
            }

            var answer = requester.MessageBoxShow(new CustomMessageBoxRequest { Title = "Pick", BBCode = "one", Buttons = labels });
            _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
            Button?[] custom =
            [
                box.CustomButton0, box.CustomButton1, box.CustomButton2, box.CustomButton3, box.CustomButton4,
                box.CustomButton5, box.CustomButton6, box.CustomButton7, box.CustomButton8, box.CustomButton9,
            ];
            var count = box.Buttons.Count;
            var same = true;
            for (var i = 0; i < custom.Length; i++)
            {
                same &= ReferenceEquals(custom[i], box.Buttons[i]);
            }

            Press(box.CustomButton9!);
            var last = await answer;
            var refused = string.Empty;
            try
            {
                _ = await requester.MessageBoxShow(new CustomMessageBoxRequest());
            }
            catch (ArgumentException)
            {
                refused += "empty";
            }

            try
            {
                _ = await requester.MessageBoxShow("text", "title", (MessageBoxButton)(-1));
            }
            catch (ArgumentOutOfRangeException)
            {
                refused += " range";
            }

            seen = $"{count} {same} {last} {refused}";
        });

        await Assert.That(seen).IsEqualTo("10 True Custom9 empty range");
    }

    /// <summary>A request from another thread is shown, and unloading the box answers the waiting requests.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MessageBoxShow_FromAnotherThreadAndUnloaded_Answers()
    {
        var seen = string.Empty;
        await Run(async (box, requester) =>
        {
            var answer = Task.Run(() => requester.MessageBoxShow("from afar"));
            _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
            box.Template = null!;
            box.Template = new();
            _ = box.ApplyTemplate();
            Press(box.OkButton);
            var first = await answer;

            var standard = requester.MessageBoxShow("waiting");
            _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
            var parent = (Microsoft.UI.Xaml.Controls.Grid)box.Parent;
            _ = parent.Children.Remove(box);
            var unloaded = await standard;
            parent.Children.Add(box);
            _ = await TestWindow.WaitUntil(() => box.IsLoaded);

            string[] only = ["Go"];
            var custom = requester.MessageBoxShow(new CustomMessageBoxRequest { Buttons = only });
            _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
            _ = parent.Children.Remove(box);
            seen = $"{first} {unloaded} {await custom}";
        });

        await Assert.That(seen).IsEqualTo("OK None None");
    }

    /// <summary>Requests that wait are answered in the order in which they arrived.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MessageBoxShow_AnswersWaitingRequestsInOrder()
    {
        var seen = string.Empty;
        await Run(async (box, requester) =>
        {
            Task[] requests = [requester.MessageBoxShow("first"), requester.MessageBoxShow("second"), requester.MessageBoxShow("third")];
            List<string> answered = [];
            foreach (var request in requests)
            {
                _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
                Press(box.OkButton);
                await request;
                var state = new char[requests.Length];
                for (var i = 0; i < state.Length; i++)
                {
                    state[i] = requests[i].IsCompleted ? '1' : '0';
                }

                answered.Add(new(state));
            }

            seen = string.Join(' ', answered);
        });

        await Assert.That(seen).IsEqualTo("100 110 111");
    }

    /// <summary>Escape and dismissal answer the message on screen with Cancel; other keys leave it waiting.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Dismissal_AnswersWithCancel()
    {
        var seen = string.Empty;
        await Run(async (box, requester) =>
        {
            var nothingWaiting = MessageBoxAsync.HandleKey(box, Windows.System.VirtualKey.Escape);
            var standard = requester.MessageBoxShow("text", "title", MessageBoxButton.YesNo);
            _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
            var enter = MessageBoxAsync.HandleKey(box, Windows.System.VirtualKey.Enter);
            var waiting = !standard.IsCompleted;
            var escape = MessageBoxAsync.HandleKey(box, Windows.System.VirtualKey.Escape);
            var answer = await standard;

            string[] only = ["Go"];
            var custom = requester.MessageBoxShow(new CustomMessageBoxRequest { Buttons = only });
            _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
            MessageBoxAsync.Dismiss(box);
            seen = $"{nothingWaiting} {enter} {waiting} {escape} {answer} {await custom}";
        });

        await Assert.That(seen).IsEqualTo("True False True True Cancel Cancel");
    }

    /// <summary>Runs a check against a box in a window of its own, then lets the box stop listening.</summary>
    /// <param name="check">The check.</param>
    /// <returns>The completion of the check.</returns>
    private static async Task Run(Func<MessageBoxAsync, TestMessageWindow, Task> check)
    {
        var name = $"message-box-{Guid.NewGuid():n}";
        var box = new MessageBoxAsync();
        var root = new Microsoft.UI.Xaml.Controls.Grid();
        root.Children.Add(box);
        var window = OpenedWindows.Track(new LibraryWindow { Content = root });
        window.Name = name;
        window.Activate();
        try
        {
            _ = await TestWindow.WaitUntil(() => box.IsLoaded);
            await check(box, new(name));
        }
        finally
        {
            box.StopListening();
            window.Close();
        }
    }

    /// <summary>Draws the requests first, because every step has to stay on the thread of the box.</summary>
    /// <returns>The requests.</returns>
    private static MessageBoxDraw[] DrawCases()
    {
        var cases = Array.Empty<MessageBoxDraw>();
        Gen.Select(
                Gen.Int[1, MessageBoxAsync.MaximumCustomButtons],
                Gen.Int[0, int.MaxValue],
                Gen.Int[0, CommandKinds - 1],
                Gen.Bool,
                static (count, press, command, retemplate) => new MessageBoxDraw(count, press, command, retemplate))
            .Array[Cases]
            .Sample(
                drawn =>
                {
                    cases = drawn;
                    return true;
                },
                iter: 1,
                threads: 1);
        return cases;
    }

    /// <summary>Gives the box an empty template when asked to.</summary>
    /// <param name="box">The box.</param>
    /// <param name="replace">Whether to replace the template.</param>
    private static void Retemplate(MessageBoxAsync box, bool replace)
    {
        if (!replace)
        {
            return;
        }

        box.Template = new();
        _ = box.ApplyTemplate();
    }

    /// <summary>Presses a button of the box.</summary>
    /// <param name="button">The button.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Press(Button button) => button.Command.Execute(null);
}
