// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Window = CrissCross.Reactive.Avalonia.UI.Controls.Window;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using Window = CrissCross.Avalonia.UI.Controls.Window;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the dialog lifecycle tests share.</summary>
internal static class DialogLifecyclePropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 40;

    /// <summary>The number of ways a dialog is closed.</summary>
    internal const int DialogEnds = 6;

    /// <summary>The ways of hiding which come before the buttons.</summary>
    internal const int HidingWays = 2;

    /// <summary>The number of ways a message box is closed.</summary>
    internal const int BoxEnds = 6;

    /// <summary>The number of ways to ask for a message box.</summary>
    internal const int Overloads = 4;

    /// <summary>The first form which takes a token or names its button.</summary>
    internal const int FirstWithToken = 2;

    /// <summary>The title of the short forms.</summary>
    internal const string Heading = "title";

    /// <summary>Opens a dialog and closes it one way.</summary>
    /// <param name="end">How it is closed.</param>
    /// <param name="refuses">Whether the first attempt to close is refused.</param>
    /// <param name="usesToken">Whether it is shown with a token.</param>
    /// <returns><see langword="true"/> when the result and events agree.</returns>
    internal static bool Closes(int end, bool refuses, bool usesToken)
    {
        using var cancellation = new CancellationTokenSource();
        return Closes(end, refuses, usesToken ? cancellation : null);
    }

    /// <summary>Opens a dialog and closes it one way.</summary>
    /// <param name="end">How it is closed.</param>
    /// <param name="refuses">Whether the first attempt to close is refused.</param>
    /// <param name="cancellation">The source of its token, when it is shown with one.</param>
    /// <returns><see langword="true"/> when the result and events agree.</returns>
    internal static bool Closes(int end, bool refuses, CancellationTokenSource? cancellation)
    {
        var dialog = new ExposedDialog { ContentPresenter = new() };
        var events = new DialogEvents(dialog) { MayClose = !refuses };
        var shown = cancellation is null ? dialog.ShowAsync() : dialog.ShowAsync(cancellation.Token);
        var results = new List<ContentDialogResult>();
        var observed = Observe(shown, results);
        var isShown = ReferenceEquals(dialog.ContentPresenter.Content, dialog) && dialog.ShowAsync().IsFaulted;
        var expected = End(dialog, end);
        if (refuses && !shown.IsCompleted && events.Closing.Count == 1)
        {
            events.MayClose = true;
            expected = End(dialog, end);
        }

        events.MayClose = true;
        expected ??= Abandon(dialog, cancellation);
        return Pump.Until(observed) && isShown && events.Agrees(dialog, expected, results, end);
    }

    /// <summary>Ends a dialog no button or call has ended.</summary>
    /// <param name="dialog">The dialog.</param>
    /// <param name="cancellation">The source of its token, when it has one.</param>
    /// <returns>The result it should give, or <see langword="null"/> when it is cancelled.</returns>
    internal static ContentDialogResult? Abandon(ContentDialog dialog, CancellationTokenSource? cancellation)
    {
        if (cancellation is null)
        {
            dialog.Hide();
            return ContentDialogResult.None;
        }

        cancellation.Cancel();
        return null;
    }

    /// <summary>Adds the result of a task to a list, or nothing when it is cancelled.</summary>
    /// <typeparam name="T">The kind of result.</typeparam>
    /// <param name="task">The task.</param>
    /// <param name="results">The list.</param>
    /// <returns>A task which ends once the result is noted.</returns>
    internal static async Task Observe<T>(Task<T> task, List<T> results)
    {
        await ((Task)task).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        if (!task.IsCompletedSuccessfully)
        {
            return;
        }

        results.Add(await task);
    }

    /// <summary>Makes one attempt to close a dialog.</summary>
    /// <param name="dialog">The dialog.</param>
    /// <param name="end">How.</param>
    /// <returns>The result it should give, or <see langword="null"/> when nothing was tried.</returns>
    internal static ContentDialogResult? End(ExposedDialog dialog, int end)
    {
        switch (end)
        {
            case 0:
                {
                    dialog.Hide();
                    return ContentDialogResult.None;
                }

            case 1:
                {
                    dialog.Hide(ContentDialogResult.Secondary);
                    return ContentDialogResult.Secondary;
                }

            case DialogEnds - 1:
                {
                    return null;
                }

            default:
                {
                    // The kinds of button follow the two ways of hiding.
                    var button = (ContentDialogButton)(end - HidingWays);
                    dialog.Press(button);
                    return button switch
                    {
                        ContentDialogButton.Primary => ContentDialogResult.Primary,
                        ContentDialogButton.Secondary => ContentDialogResult.Secondary,
                        _ => ContentDialogResult.None,
                    };
                }
        }
    }

    /// <summary>Shows a message box one way and closes it another.</summary>
    /// <param name="overload">Which way it is shown.</param>
    /// <param name="end">How it is closed.</param>
    /// <param name="refuses">Whether the first attempt to close is refused.</param>
    /// <returns><see langword="true"/> when the result agrees.</returns>
    internal static bool Answers(int overload, int end, bool refuses)
    {
        var owner = new Window();
        owner.Show();
        try
        {
            using var cancellation = new CancellationTokenSource();
            return Answers(overload, end, refuses, owner, cancellation);
        }
        finally
        {
            owner.Close();
        }
    }

    /// <summary>Shows a message box one way and closes it another.</summary>
    /// <param name="overload">Which way it is shown.</param>
    /// <param name="end">How it is closed.</param>
    /// <param name="refuses">Whether the first attempt to close is refused.</param>
    /// <param name="owner">The owner, for the forms which take one.</param>
    /// <param name="cancellation">The source of the token, for the forms which take one.</param>
    /// <returns><see langword="true"/> when the result agrees.</returns>
    internal static bool Answers(int overload, int end, bool refuses, Window owner, CancellationTokenSource cancellation)
    {
        var box = new ExposedBox();
        var mayClose = !refuses;
        box.Closing += (_, e) => e.Cancel = !mayClose;
        var shown = Show(box, overload, owner, cancellation);
        var results = new List<MessageBoxResult>();
        var observed = Observe(shown, results);
        var expected = EndBox(box, end);
        var isHeld = !refuses || end == BoxEnds - 1 || (box.IsVisible && !shown.IsCompleted);
        mayClose = true;
        expected = refuses ? EndBox(box, end) : expected;
        expected ??= Dismiss(box, overload >= FirstWithToken ? cancellation : null);
        return Pump.Until(observed)
            && Every.One(
                isHeld,
                expected is null ? shown.IsCanceled : results.Count == 1 && results[0] == expected,
                !box.IsVisible,
                box.Closings > 0,
                box.Closures == 1,
                box.Topmost);
    }

    /// <summary>Ends a message box nothing else has ended.</summary>
    /// <param name="box">The box.</param>
    /// <param name="cancellation">The source of its token, when it has one.</param>
    /// <returns>The result it should give, or <see langword="null"/> when it is cancelled.</returns>
    internal static MessageBoxResult? Dismiss(ExposedBox box, CancellationTokenSource? cancellation)
    {
        if (cancellation is null)
        {
            box.Close();
            return MessageBoxResult.None;
        }

        cancellation.Cancel();
        return null;
    }

    /// <summary>Shows a message box by one of its forms.</summary>
    /// <param name="box">The box.</param>
    /// <param name="overload">Which form.</param>
    /// <param name="owner">The owner, for the forms which take one.</param>
    /// <param name="source">The source of the token, for the forms which take one.</param>
    /// <returns>The task for its result.</returns>
    internal static Task<MessageBoxResult> Show(ExposedBox box, int overload, Window owner, CancellationTokenSource source) => overload switch
    {
        0 => box.ShowDialogAsync(),
        1 => box.ShowDialogAsync(owner),
        FirstWithToken => box.ShowDialogAsync(source.Token),
        _ => box.ShowDialogAsync(owner, source.Token),
    };

    /// <summary>Makes one attempt to close a message box.</summary>
    /// <param name="box">The box.</param>
    /// <param name="end">How.</param>
    /// <returns>The result it should give, or <see langword="null"/> when nothing was tried.</returns>
    internal static MessageBoxResult? EndBox(ExposedBox box, int end)
    {
        switch (end)
        {
            case 0:
                {
                    box.Close(MessageBoxResult.Primary);
                    return MessageBoxResult.Primary;
                }

            case 1:
                {
                    box.Press(MessageBoxButton.Primary);
                    return MessageBoxResult.Primary;
                }

            case Overloads - HidingWays:
                {
                    box.Press(MessageBoxButton.Secondary);
                    return MessageBoxResult.Secondary;
                }

            case Overloads - 1:
                {
                    box.Press(MessageBoxButton.Close);
                    return MessageBoxResult.None;
                }

            case Overloads:
                {
                    box.Close();
                    return MessageBoxResult.None;
                }

            default:
                {
                    return null;
                }
        }
    }

    /// <summary>Asks for a message box by one of the short forms.</summary>
    /// <param name="overload">Which form.</param>
    /// <param name="buttons">The button asked for.</param>
    /// <param name="letters">The text.</param>
    /// <returns><see langword="true"/> when the box shows what was asked.</returns>
    internal static bool Asks(int overload, MessageBoxButton buttons, char[] letters)
    {
        var text = new string(letters);
        var owner = new Window();
        owner.Show();
        try
        {
            var boxes = new List<MessageBox>();
            using var opened = Window.WindowOpenedEvent.AddClassHandler<MessageBox>((opening, _) => boxes.Add(opening));
            return Asks(overload, buttons, text, owner, boxes);
        }
        finally
        {
            owner.Close();
        }
    }

    /// <summary>Asks for a message box by one of the short forms.</summary>
    /// <param name="overload">Which form.</param>
    /// <param name="buttons">The button asked for.</param>
    /// <param name="text">The text.</param>
    /// <param name="owner">The owner, for the form which takes one.</param>
    /// <param name="boxes">Receives the boxes opened.</param>
    /// <returns><see langword="true"/> when the box shows what was asked.</returns>
    internal static bool Asks(int overload, MessageBoxButton buttons, string text, Window owner, List<MessageBox> boxes)
    {
        var shown = overload switch
        {
            0 => MessageBoxAsync.ShowAsync(text),
            1 => MessageBoxAsync.ShowAsync(text, Heading),
            FirstWithToken => MessageBoxAsync.ShowAsync(text, Heading, buttons),
            _ => MessageBoxAsync.ShowAsync(text, Heading, buttons, owner),
        };
        if (boxes is not [var box])
        {
            return false;
        }

        var results = new List<MessageBoxResult>();
        var observed = Observe(shown, results);
        var asked = overload >= FirstWithToken ? buttons : MessageBoxButton.Close;
        var isAsked = Every.One(
            Equals(box.Content, text),
            box.Title == (overload == 0 ? string.Empty : Heading),
            box.PrimaryButtonText == (asked == MessageBoxButton.Primary ? "OK" : string.Empty),
            box.SecondaryButtonText == (asked == MessageBoxButton.Secondary ? "Cancel" : string.Empty),
            box.CloseButtonText == (asked == MessageBoxButton.Close ? "Close" : string.Empty));
        box.Close(MessageBoxResult.Secondary);
        return Pump.Until(observed) && isAsked && results is [MessageBoxResult.Secondary];
    }

    /// <summary>A message box which records its closing.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedBox: {Closures}")]
    internal sealed class ExposedBox : MessageBox
    {
        /// <summary>Gets the attempts to close.</summary>
        internal int Closings { get; private set; }

        /// <summary>Gets the times closed.</summary>
        internal int Closures { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(MessageBox);

        /// <summary>Presses a button.</summary>
        /// <param name="button">The button.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press(MessageBoxButton button) => OnButtonClick(button);

        /// <inheritdoc/>
        protected override void OnClosing(WindowClosingEventArgs e)
        {
            if (e is not null)
            {
                Closings++;
            }

            base.OnClosing(e!);
        }

        /// <inheritdoc/>
        protected override void OnClosed(EventArgs e)
        {
            if (e is not null)
            {
                Closures++;
            }

            base.OnClosed(e!);
        }
    }

    /// <summary>Records what a dialog raises, and refuses to close it while told to.</summary>
    [System.Diagnostics.DebuggerDisplay("DialogEvents: {Closing.Count}")]
    internal sealed class DialogEvents
    {
        /// <summary>The results of the closed events.</summary>
        private readonly List<ContentDialogResult> _closed = [];

        /// <summary>The buttons of the click events.</summary>
        private readonly List<ContentDialogButton> _clicked = [];

        /// <summary>The routed events heard.</summary>
        private readonly List<object?> _routed = [];

        /// <summary>The times opened.</summary>
        private int _opened;

        /// <summary>Initializes a new instance of the <see cref="DialogEvents"/> class.</summary>
        /// <param name="dialog">The dialog.</param>
        internal DialogEvents(ContentDialog dialog)
        {
            dialog.Opened += (_, _) => _opened++;
            dialog.Closing += (_, e) =>
            {
                Closing.Add(e.Result);
                e.Cancel = !MayClose;
            };
            dialog.ButtonClicked += (_, e) => _clicked.Add(e.Button);
            dialog.Closed += (_, e) => _closed.Add(e.Result);
            dialog.AddHandler(ContentDialog.OpenedEvent, (_, e) => _routed.Add(e.RoutedEvent));
            dialog.AddHandler(ContentDialog.ClosingEvent, (_, e) => _routed.Add(e.RoutedEvent));
            dialog.AddHandler(ContentDialog.ButtonClickedEvent, (_, e) => _routed.Add(e.RoutedEvent));
            dialog.AddHandler(ContentDialog.ClosedEvent, (_, e) => _routed.Add(e.RoutedEvent));
        }

        /// <summary>Gets the results the closing events carried.</summary>
        internal List<ContentDialogResult> Closing { get; } = [];

        /// <summary>Gets or sets a value indicating whether closing is allowed.</summary>
        internal bool MayClose { get; set; }

        /// <summary>Checks the events against how the dialog ended.</summary>
        /// <param name="dialog">The dialog.</param>
        /// <param name="expected">The result, or <see langword="null"/> when the show was cancelled.</param>
        /// <param name="results">The results the show gave.</param>
        /// <param name="end">How it was closed.</param>
        /// <returns><see langword="true"/> when they agree.</returns>
        internal bool Agrees(ExposedDialog dialog, ContentDialogResult? expected, List<ContentDialogResult> results, int end)
        {
            var result = expected ?? ContentDialogResult.None;
            var isClick = end is >= HidingWays and < DialogEnds - 1;
            return Every.One(
                expected is null ? results.Count == 0 : results.Count == 1 && results[0] == result,
                _opened == 1,
                _closed.Count == 1 && _closed[0] == result,
                dialog.Results.SequenceEqual(_closed),
                _clicked.SequenceEqual(dialog.Buttons),
                !isClick || _clicked.Count > 0,
                _routed.Count == _opened + Closing.Count + _clicked.Count + _closed.Count,
                dialog.ContentPresenter!.Content is null);
        }
    }

    /// <summary>A dialog which records its button presses and results.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedDialog: {Results.Count}")]
    internal sealed class ExposedDialog : ContentDialog
    {
        /// <summary>Gets the buttons pressed.</summary>
        internal List<ContentDialogButton> Buttons { get; } = [];

        /// <summary>Gets the results closed with.</summary>
        internal List<ContentDialogResult> Results { get; } = [];

        /// <summary>Presses a button.</summary>
        /// <param name="button">The button.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press(ContentDialogButton button) => OnButtonClick(button);

        /// <inheritdoc/>
        protected override void OnButtonClick(ContentDialogButton button)
        {
            Buttons.Add(button);
            base.OnButtonClick(button);
        }

        /// <inheritdoc/>
        protected override void OnClosed(ContentDialogResult result)
        {
            if (Enum.IsDefined(result))
            {
                Results.Add(result);
            }

            base.OnClosed(result);
        }
    }
}
