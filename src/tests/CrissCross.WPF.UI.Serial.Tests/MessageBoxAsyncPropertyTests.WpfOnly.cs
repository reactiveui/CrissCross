// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>MessageBoxAsync</c>.</summary>
public sealed class MessageBoxAsyncPropertyTests
{
    /// <summary>The heading of a request.</summary>
    private const string Heading = "title";

    /// <summary>Verifies only close starts on show, custom buttons wait for a request, and every button is its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InitializeComponent_CreatesEveryButton()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const int CustomButtons = 10;
            var box = new MessageBoxAsync();
            box.InitializeComponent();
            var starts = box.Visibility == System.Windows.Visibility.Collapsed
                && box.Buttons.Count == 1 && ReferenceEquals(box.Buttons[0], box.CloseButton)
                && box.CustomButton0 is null && box.CustomButton9 is null;
            var labels = new string[CustomButtons];
            Array.Fill(labels, "choice");
            var (window, requester) = Host(box);
            var answer = requester.MessageBoxShow(new CustomMessageBoxRequest { Title = Heading, BBCode = "text", Buttons = labels });
            if (!await UiWait.Until(box, () => box.Visibility == System.Windows.Visibility.Visible, System.Windows.UIElement.VisibilityProperty))
            {
                return false;
            }

            await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            System.Windows.Controls.Button?[] buttons =
            [
                box.CloseButton,
                box.OkButton,
                box.YesButton,
                box.NoButton,
                box.CancelButton,
                box.CustomButton0,
                box.CustomButton1,
                box.CustomButton2,
                box.CustomButton3,
                box.CustomButton4,
                box.CustomButton5,
                box.CustomButton6,
                box.CustomButton7,
                box.CustomButton8,
                box.CustomButton9,
            ];
            var distinct = new HashSet<object>(ReferenceEqualityComparer.Instance);
            foreach (var button in buttons)
            {
                if (button is null || !distinct.Add(button))
                {
                    return false;
                }
            }

            box.CustomButton0!.Command!.Execute(null);
            var answered = await UiWait.Within(answer);
            window.Close();
            return answered && starts;
        }
    }

    /// <summary>Verifies each standard button is made once, whatever order the buttons are first read in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StandardButtons_AreMadeOnceInAnyOrder()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Func<MessageBoxAsync, System.Windows.Controls.Button>[] standard =
            [
                static box => box.CloseButton,
                static box => box.OkButton,
                static box => box.YesButton,
                static box => box.NoButton,
                static box => box.CancelButton,
            ];
            Gen.Int[0, standard.Length - 1].Array.Sample(
                reads =>
                {
                    var box = new MessageBoxAsync();
                    var first = new Dictionary<int, System.Windows.Controls.Button>();
                    foreach (var read in reads)
                    {
                        var button = standard[read](box);
                        if (!first.TryAdd(read, button) && !ReferenceEquals(first[read], button))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies each close command can run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseCommands_CanRun()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var box = new MessageBoxAsync();
            System.Windows.Input.ICommand[] commands = [box.CloseCommand, box.CloseTrueCommand, box.CloseFalseCommand];
            foreach (var command in commands)
            {
                if (!command.CanExecute(null))
                {
                    return false;
                }

                command.Execute(null);
            }

            return true;
        }
    }

    /// <summary>Verifies each custom button answers the request with its own result and hides the box.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomButtons_AnswerWithTheirOwnResult()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const int CustomButtons = 10;
            var box = new MessageBoxAsync();
            var labels = new string[CustomButtons];
            for (var i = 0; i < CustomButtons; i++)
            {
                labels[i] = $"choice{i}";
            }

            var (window, requester) = Host(box);
            for (var index = 0; index < CustomButtons; index++)
            {
                var request = new CustomMessageBoxRequest { Title = Heading, BBCode = "text", Buttons = labels };
                var answer = requester.MessageBoxShow(request);
                if (!await UiWait.Until(box, () => box.Visibility == System.Windows.Visibility.Visible, System.Windows.UIElement.VisibilityProperty))
                {
                    return false;
                }

                // Lets the handler clear the previous answer before this one is given.
                await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                box.Buttons[index].Command!.Execute(null);
                if (!await UiWait.Within(answer)
                    || await answer != CustomMessageBoxResult.Custom0 + index
                    || box.Visibility != System.Windows.Visibility.Collapsed)
                {
                    return false;
                }
            }

            window.Close();
            return true;
        }
    }

    /// <summary>Verifies each standard button set shows its buttons and answers with the one pressed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StandardButtons_AnswerTheRequest()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var box = new MessageBoxAsync();
            var (window, requester) = Host(box);
            foreach (var set in Enum.GetValues<System.Windows.MessageBoxButton>())
            {
                var answer = requester.MessageBoxShow("text", Heading, set);
                if (set is not (System.Windows.MessageBoxButton.OK or System.Windows.MessageBoxButton.OKCancel
                    or System.Windows.MessageBoxButton.YesNo or System.Windows.MessageBoxButton.YesNoCancel))
                {
                    // Sets such as Abort/Retry/Ignore have no buttons here.
                    try
                    {
                        _ = await answer;
                        return false;
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        continue;
                    }
                }

                if (!await Shown(box))
                {
                    return false;
                }

                box.Buttons[0].Command!.Execute(null);
                if (!await UiWait.Within(answer)
                    || await answer != Expected(set)
                    || box.Visibility != System.Windows.Visibility.Collapsed)
                {
                    return false;
                }
            }

            window.Close();
            return true;
        }
    }

    /// <summary>Verifies a request made while the box is up waits for the one before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondRequests_WaitForTheFirst()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var box = new MessageBoxAsync();
            var (window, requester) = Host(box);
            var standard = requester.MessageBoxShow("one");
            if (!await Shown(box))
            {
                return false;
            }

            var custom = requester.MessageBoxShow(new CustomMessageBoxRequest { Title = Heading, BBCode = "two", Buttons = ["only"] });
            var later = requester.MessageBoxShow("three", Heading);
            var waiting = !custom.IsCompleted && !later.IsCompleted;
            const int MaximumAnswers = 10;
            for (var tries = 0; tries < MaximumAnswers && !(custom.IsCompleted && later.IsCompleted); tries++)
            {
                if (!await Shown(box))
                {
                    return false;
                }

                await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                box.Buttons[0].Command!.Execute(null);
                _ = await UiWait.Until(box, () => box.Visibility != System.Windows.Visibility.Visible, System.Windows.UIElement.VisibilityProperty);
            }

            var answered = await UiWait.Within(Task.WhenAll(standard, custom, later));
            window.Close();
            return waiting && answered;
        }
    }

    /// <summary>Verifies a custom request needs a button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomRequest_WithoutButtons_Throws()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var box = new MessageBoxAsync();
            var (window, requester) = Host(box);
            try
            {
                _ = await requester.MessageBoxShow(new CustomMessageBoxRequest { Title = Heading, BBCode = "text", Buttons = [] });
                return false;
            }
            catch (ArgumentException)
            {
                window.Close();
                return true;
            }
        }
    }

    /// <summary>Waits for the box to show and for its handler to settle.</summary>
    /// <param name="box">The box.</param>
    /// <returns>True if the box showed.</returns>
    private static async Task<bool> Shown(MessageBoxAsync box)
    {
        var shown = await UiWait.Until(box, () => box.Visibility == System.Windows.Visibility.Visible, System.Windows.UIElement.VisibilityProperty);

        // Lets the handler clear the previous answer before the next one is given.
        await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        return shown;
    }

    /// <summary>Gives the answer of the first button of a set.</summary>
    /// <param name="set">The buttons asked for.</param>
    /// <returns>The answer.</returns>
    private static System.Windows.MessageBoxResult Expected(System.Windows.MessageBoxButton set) =>
        set is System.Windows.MessageBoxButton.OK or System.Windows.MessageBoxButton.OKCancel
            ? System.Windows.MessageBoxResult.OK
            : System.Windows.MessageBoxResult.Yes;

    /// <summary>Puts a box in a window of its own name and loads it, so it answers requests for that name.</summary>
    /// <param name="box">The box.</param>
    /// <returns>The window and a sender of requests to it.</returns>
    private static Drawn<System.Windows.Window, ICanShowMessages> Host(MessageBoxAsync box)
    {
        var name = $"box{Guid.NewGuid():N}";
        var window = new System.Windows.Window { Name = name, Content = box };
        window.Show();
        box.RaiseEvent(new(System.Windows.FrameworkElement.LoadedEvent));
        return Drawn.Of<System.Windows.Window, ICanShowMessages>(window, new BoxRequester(name));
    }

    /// <summary>A sender of messages.</summary>
    /// <param name="Owner">The window name.</param>
    private sealed record BoxRequester(string Owner) : ICanShowMessages;
}
