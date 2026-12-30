// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
#else
using CrissCross.WinUI.UI.Controls;
#endif
using Control = Microsoft.UI.Xaml.Controls.Control;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows message requests over the content of a window and returns the button that the user chose.</summary>
/// <remarks>
/// The windows of this package contain one. Requests that arrive while a message is shown wait for their turn. Escape and a
/// click outside the message dismiss it with the result Cancel.
/// </remarks>
[TemplatePart(Name = ElementOverlay, Type = typeof(UIElement))]
[TemplatePart(Name = ElementMessage, Type = typeof(UIElement))]
[DebuggerDisplay("MessageBoxAsync: {Title}")]
public partial class MessageBoxAsync : Control, IListenForMessages
{
    /// <summary>Property for <see cref="Buttons"/>.</summary>
    public static readonly DependencyProperty ButtonsProperty = DependencyProperty.Register(
        nameof(Buttons),
        typeof(ObservableCollection<Button>),
        typeof(MessageBoxAsync),
        new(null));

    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(MessageBoxAsync),
        new(string.Empty));

    /// <summary>Property for <see cref="Message"/>.</summary>
    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message),
        typeof(object),
        typeof(MessageBoxAsync),
        new(null));

    /// <summary>The number of custom buttons in a message.</summary>
    internal const int MaximumCustomButtons = 10;

    /// <summary>The template part that covers the window.</summary>
    private const string ElementOverlay = "PART_Overlay";

    /// <summary>The template part with the message.</summary>
    private const string ElementMessage = "PART_Message";

    /// <summary>The smallest height of a button.</summary>
    private const int DialogButtonMinHeight = 21;

    /// <summary>The smallest width of a button.</summary>
    private const int DialogButtonMinWidth = 65;

    /// <summary>The space before a button.</summary>
    private const int DialogButtonLeftMargin = 4;

    /// <summary>The space below the message.</summary>
    private const int MessageContentBottomMargin = 8;

    /// <summary>The handler of a tap on the message, held so that attaching and detaching use one delegate.</summary>
    private static readonly TappedEventHandler _messageTapped = OnMessageTapped;

    /// <summary>The commands of the custom buttons.</summary>
    private readonly StateCommand[] _customCommands = new StateCommand[MaximumCustomButtons];

    /// <summary>The custom buttons of the latest requests.</summary>
    private readonly Button?[] _customButtons = new Button?[MaximumCustomButtons];

    /// <summary>Records the OK result.</summary>
    private readonly StateCommand _closeOkCommand;

    /// <summary>The values that change.</summary>
    private MessageBoxAsyncState _state = new() { Queue = Task.CompletedTask };

    /// <summary>Initializes a new instance of the <see cref="MessageBoxAsync"/> class.</summary>
    public MessageBoxAsync()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(MessageBoxAsync));
        Visibility = Visibility.Collapsed;
        _closeOkCommand = CreateCommand(MessageBoxResult.OK);
        CloseTrueCommand = CreateCommand(MessageBoxResult.Yes);
        CloseFalseCommand = CreateCommand(MessageBoxResult.No);
        CloseCommand = CreateCommand(MessageBoxResult.Cancel);
        for (var index = 0; index < MaximumCustomButtons; index++)
        {
            var result = GetCustomResult(index);
            _customCommands[index] = new(() => _state.CustomResult?.TrySetResult(result), static () => true);
        }

        CancelButton = CreateDialogButton("Cancel", CloseCommand);
        CloseButton = CreateDialogButton("Close", CloseCommand);
        YesButton = CreateDialogButton("Yes", CloseTrueCommand);
        NoButton = CreateDialogButton("No", CloseFalseCommand);
        OkButton = CreateDialogButton("Ok", _closeOkCommand);
        SetValue(ButtonsProperty, new ObservableCollection<Button>([CloseButton]));
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<MessageBoxAsync>(static element => element.OnUnloaded());
        KeyDown += OnKeyDown;
    }

    /// <summary>Gets the buttons of the message on screen.</summary>
    public ObservableCollection<Button> Buttons => (ObservableCollection<Button>)GetValue(ButtonsProperty);

    /// <summary>Gets the title of the message on screen.</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        private set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets the content of the message on screen.</summary>
    public object? Message
    {
        get => GetValue(MessageProperty);
        private set => SetValue(MessageProperty, value);
    }

    /// <summary>Gets the command that answers the current standard request with Cancel.</summary>
    public ICommand CloseCommand { get; }

    /// <summary>Gets the command that answers the current standard request with No.</summary>
    public ICommand CloseFalseCommand { get; }

    /// <summary>Gets the command that answers the current standard request with Yes.</summary>
    public ICommand CloseTrueCommand { get; }

    /// <summary>Gets the Cancel button.</summary>
    public Button CancelButton { get; }

    /// <summary>Gets the Close button. It reports Cancel.</summary>
    public Button CloseButton { get; }

    /// <summary>Gets the Yes button, which is the default action of a question.</summary>
    public Button YesButton { get; }

    /// <summary>Gets the No button.</summary>
    public Button NoButton { get; }

    /// <summary>Gets the OK button, which is the default action of a message.</summary>
    public Button OkButton { get; }

    /// <summary>Gets the first custom button of the latest request that has one.</summary>
    /// <value>Null until a request creates this button. It is the default action.</value>
    public Button? CustomButton0 => _customButtons[0];

    /// <summary>Gets the second custom button of the latest request that has one.</summary>
    public Button? CustomButton1 => _customButtons[1];

    /// <summary>Gets the third custom button of the latest request that has one.</summary>
    public Button? CustomButton2 => _customButtons[2];

    /// <summary>Gets the fourth custom button of the latest request that has one.</summary>
    public Button? CustomButton3 => _customButtons[3];

    /// <summary>Gets the fifth custom button of the latest request that has one.</summary>
    public Button? CustomButton4 => _customButtons[4];

    /// <summary>Gets the sixth custom button of the latest request that has one.</summary>
    public Button? CustomButton5 => _customButtons[5];

    /// <summary>Gets the seventh custom button of the latest request that has one.</summary>
    public Button? CustomButton6 => _customButtons[6];

    /// <summary>Gets the eighth custom button of the latest request that has one.</summary>
    public Button? CustomButton7 => _customButtons[7];

    /// <summary>Gets the ninth custom button of the latest request that has one.</summary>
    public Button? CustomButton8 => _customButtons[8];

    /// <summary>Gets the tenth custom button of the latest request that has one.</summary>
    public Button? CustomButton9 => _customButtons[9];

    /// <summary>Gets the result of a custom button.</summary>
    /// <param name="index">The position of the button.</param>
    /// <returns>The result.</returns>
    internal static CustomMessageBoxResult GetCustomResult(int index) => CustomMessageBoxResult.Custom0 + index;

    /// <summary>Answers the message on screen with Cancel.</summary>
    /// <param name="box">The message box.</param>
    internal static void Dismiss(MessageBoxAsync box)
    {
        _ = box._state.StandardResult?.TrySetResult(MessageBoxResult.Cancel);
        _ = box._state.CustomResult?.TrySetResult(CustomMessageBoxResult.Cancel);
    }

    /// <summary>Dismisses the message when Escape is pressed.</summary>
    /// <param name="box">The message box.</param>
    /// <param name="key">The pressed key.</param>
    /// <returns>Whether the key must go no further.</returns>
    internal static bool HandleKey(MessageBoxAsync box, Windows.System.VirtualKey key)
    {
        if (key != Windows.System.VirtualKey.Escape)
        {
            return false;
        }

        Dismiss(box);
        return true;
    }

    /// <summary>Answers the message with Cancel for a tap outside it, which the tap is then used up by.</summary>
    /// <param name="box">The message box.</param>
    /// <returns>Always <see langword="true"/>.</returns>
    internal static bool DismissFromOutside(MessageBoxAsync box)
    {
        Dismiss(box);
        return true;
    }

    /// <summary>Queues a message request for the thread of the window and passes on its answer or error.</summary>
    /// <typeparam name="T">The type of the answer.</typeparam>
    /// <param name="tryEnqueue">Queues work for the thread, and returns false when the thread takes no more.</param>
    /// <param name="show">Shows the message.</param>
    /// <returns>The answer.</returns>
    internal static Task<T> QueueAsync<T>(Func<Action, bool> tryEnqueue, Func<Task<T>> show)
    {
        var result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        return tryEnqueue(() => _ = CompleteAsync(show, result))
            ? result.Task
            : Task.FromException<T>(new InvalidOperationException("The window of the message box is closed."));
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (_state.Overlay is not null)
        {
            _state.Overlay.Tapped -= OnOverlayTapped;
        }

        if (_state.Message is not null)
        {
            _state.Message.Tapped -= _messageTapped;
        }

        _state = _state with { Overlay = GetTemplateChild(ElementOverlay) as UIElement, Message = GetTemplateChild(ElementMessage) as UIElement };
        if (_state.Overlay is not null)
        {
            _state.Overlay.Tapped += OnOverlayTapped;
        }

        if (_state.Message is null)
        {
            return;
        }

        _state.Message.Tapped += _messageTapped;
    }

    /// <summary>Creates a button of a message.</summary>
    /// <param name="content">The text on the button.</param>
    /// <param name="command">The command to run.</param>
    /// <returns>The button.</returns>
    private static Button CreateDialogButton(string content, ICommand command) =>
        new() { Content = content, Command = command, MinHeight = DialogButtonMinHeight, MinWidth = DialogButtonMinWidth, Margin = new(DialogButtonLeftMargin, 0, 0, 0) };

    /// <summary>Creates the element that shows the text of a message.</summary>
    /// <param name="bbcode">The text.</param>
    /// <returns>The element.</returns>
    private static BBCodeBlock CreateMessage(string bbcode) =>
        new() { BBCode = bbcode, TextWrapping = TextWrapping.Wrap, Margin = new(0, 0, 0, MessageContentBottomMargin) };

    /// <summary>Keeps a click on the message from dismissing it.</summary>
    /// <param name="sender">The message.</param>
    /// <param name="e">The event data.</param>
    [ExcludeFromCodeCoverage]
    private static void OnMessageTapped(object sender, TappedRoutedEventArgs e) => e.Handled = true;

    /// <summary>Shows a message and passes on its answer or error.</summary>
    /// <typeparam name="T">The type of the answer.</typeparam>
    /// <param name="show">Shows the message.</param>
    /// <param name="result">Receives the answer.</param>
    /// <returns>A task that completes with the answer.</returns>
    private static async Task CompleteAsync<T>(Func<Task<T>> show, TaskCompletionSource<T> result)
    {
        try
        {
            result.SetResult(await show().ConfigureAwait(true));
        }
        catch (Exception exception)
        {
            result.SetException(exception);
        }
    }

    /// <summary>Creates a command that answers a standard request.</summary>
    /// <param name="result">The answer.</param>
    /// <returns>The command.</returns>
    private StateCommand CreateCommand(MessageBoxResult result) =>
        new(() => _state.StandardResult?.TrySetResult(result), static () => true);

    /// <summary>Starts receiving the message requests of the window.</summary>
    /// <param name="sender">This control.</param>
    /// <param name="e">The event data.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        this.ListenForMessages(message => ShowOnUiThreadAsync(() => ShowStandardAsync(message.Message, message.Title, message.Buttons)));
        this.ListenForCustomMessages(request => ShowOnUiThreadAsync(() => ShowCustomAsync(request)));
    }

    /// <summary>Ends the message on screen without an answer when the window goes away.</summary>
    private void OnUnloaded()
    {
        _ = _state.StandardResult?.TrySetResult(MessageBoxResult.None);
        _ = _state.CustomResult?.TrySetResult(CustomMessageBoxResult.None);
    }

    /// <summary>Dismisses the message when the user clicks outside it.</summary>
    /// <param name="sender">The area around the message.</param>
    /// <param name="e">The event data.</param>
    [ExcludeFromCodeCoverage]
    private void OnOverlayTapped(object sender, TappedRoutedEventArgs e) => e.Handled |= DismissFromOutside(this);

    /// <summary>Dismisses the message when the user presses Escape.</summary>
    /// <param name="sender">This control.</param>
    /// <param name="e">The pressed key.</param>
    [ExcludeFromCodeCoverage]
    private void OnKeyDown(object sender, KeyRoutedEventArgs e) => e.Handled |= HandleKey(this, e.Key);

    /// <summary>Runs a message request on the thread of the window.</summary>
    /// <typeparam name="T">The type of the answer.</typeparam>
    /// <param name="show">Shows the message.</param>
    /// <returns>The answer.</returns>
    private Task<T> ShowOnUiThreadAsync<T>(Func<Task<T>> show) =>
        DispatcherQueue.HasThreadAccess
            ? show()
            : QueueAsync(work => DispatcherQueue.TryEnqueue(() => work()), show);

    /// <summary>Shows a message with custom buttons.</summary>
    /// <param name="request">The title, the text and the buttons. Only the first ten buttons are used.</param>
    /// <returns>The answer.</returns>
    /// <exception cref="ArgumentException">The request has no buttons.</exception>
    private Task<CustomMessageBoxResult> ShowCustomAsync(CustomMessageBoxRequest request)
    {
        if (request.Buttons.Count == 0)
        {
            throw new ArgumentException("At least one custom button is required.", nameof(request));
        }

        return ShowInTurnAsync(
            request.Title,
            request.BBCode,
            () => CreateCustomButtons(request.Buttons),
            async () =>
            {
                TaskCompletionSource<CustomMessageBoxResult>? customResult = new(TaskCreationOptions.RunContinuationsAsynchronously);
                _state = _state with { CustomResult = customResult };
                var answer = await _state.CustomResult.Task.ConfigureAwait(true);
                _state = _state with { CustomResult = null };
                return answer;
            });
    }

    /// <summary>Shows a message with standard buttons.</summary>
    /// <param name="bbcode">The text.</param>
    /// <param name="title">The title, or an empty string for none.</param>
    /// <param name="button">The buttons.</param>
    /// <returns>The answer.</returns>
    private Task<MessageBoxResult> ShowStandardAsync(string bbcode, string title, MessageBoxButton button)
    {
        var buttons = GetStandardButtons(button);
        return ShowInTurnAsync(
            title,
            bbcode,
            () => buttons,
            async () =>
            {
                TaskCompletionSource<MessageBoxResult>? standardResult = new(TaskCreationOptions.RunContinuationsAsynchronously);
                _state = _state with { StandardResult = standardResult };
                var answer = await _state.StandardResult.Task.ConfigureAwait(true);
                _state = _state with { StandardResult = null };
                return answer;
            });
    }

    /// <summary>Shows a message once all earlier ones are closed.</summary>
    /// <typeparam name="T">The type of the answer.</typeparam>
    /// <param name="title">The title.</param>
    /// <param name="bbcode">The text.</param>
    /// <param name="getButtons">Gets the buttons when the message is shown.</param>
    /// <param name="waitForAnswer">Waits for the answer.</param>
    /// <returns>The answer.</returns>
    private async Task<T> ShowInTurnAsync<T>(string title, string bbcode, Func<List<Button>> getButtons, Func<Task<T>> waitForAnswer)
    {
        var earlier = _state.Queue;
        var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _state = _state with { Queue = closed.Task };
        await earlier.ConfigureAwait(true);
        try
        {
            Title = title;
            Message = CreateMessage(bbcode);
            Buttons.Clear();
            var buttons = getButtons();
            foreach (var button in buttons)
            {
                Buttons.Add(button);
            }

            var answer = waitForAnswer();
            Visibility = Visibility.Visible;

            // The buttons are in the visual tree after the next layout pass.
            _ = DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () => buttons[0].Focus(FocusState.Programmatic));
            return await answer.ConfigureAwait(true);
        }
        finally
        {
            Visibility = Visibility.Collapsed;
            closed.SetResult();
        }
    }

    /// <summary>Creates the buttons of a custom message.</summary>
    /// <param name="labels">The texts on the buttons.</param>
    /// <returns>The buttons, in the order of the texts.</returns>
    private List<Button> CreateCustomButtons(IReadOnlyList<string> labels)
    {
        var count = Math.Min(labels.Count, MaximumCustomButtons);
        var buttons = new List<Button>(count);
        for (var index = 0; index < count; index++)
        {
            var button = CreateDialogButton(labels[index], _customCommands[index]);
            _customButtons[index] = button;
            buttons.Add(button);
        }

        return buttons;
    }

    /// <summary>Gets the buttons of a standard message.</summary>
    /// <param name="button">The requested buttons.</param>
    /// <returns>The buttons, in display order.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value does not exist.</exception>
    private List<Button> GetStandardButtons(MessageBoxButton button) => button switch
    {
        MessageBoxButton.OK => [OkButton],
        MessageBoxButton.OKCancel => [OkButton, CancelButton],
        MessageBoxButton.YesNo => [YesButton, NoButton],
        MessageBoxButton.YesNoCancel => [YesButton, NoButton, CancelButton],
        _ => throw new ArgumentOutOfRangeException(nameof(button), button, null),
    };
}
