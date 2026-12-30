// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxResult = System.Windows.MessageBoxResult;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows message requests in a window overlay and returns a standard or custom button result.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class MessageBoxAsync : IListenForMessages
{
    /// <summary>Identifies the Buttons dependency property.</summary>
    public static readonly DependencyProperty ButtonsProperty;

    /// <summary>Minimum dialog button height.</summary>
    private const int DialogButtonMinHeight = 21;

    /// <summary>Minimum dialog button width.</summary>
    private const int DialogButtonMinWidth = 65;

    /// <summary>Left margin applied between dialog buttons.</summary>
    private const int DialogButtonLeftMargin = 4;

    /// <summary>Polling delay while waiting for a dialog result.</summary>
    private const int MessagePollingDelayMilliseconds = 100;

    /// <summary>Bottom margin applied to message content.</summary>
    private const int MessageContentBottomMargin = 8;

    /// <summary>Identifies the read-only Buttons dependency property.</summary>
    private static readonly DependencyPropertyKey ButtonsPropertyKey;

    /// <summary>Records the standard OK result.</summary>
    private readonly ReactiveCommand<Unit, MessageBoxResult>? _closeOkCommand;

    /// <summary>Records the result of the first custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom0Command;

    /// <summary>Records the result of the second custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom1Command;

    /// <summary>Records the result of the third custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom2Command;

    /// <summary>Records the result of the fourth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom3Command;

    /// <summary>Records the result of the fifth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom4Command;

    /// <summary>Records the result of the sixth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom5Command;

    /// <summary>Records the result of the seventh custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom6Command;

    /// <summary>Records the result of the eighth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom7Command;

    /// <summary>Records the result of the ninth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom8Command;

    /// <summary>Records the result of the tenth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom9Command;

    /// <summary>The values that change while the instance is in use.</summary>
    private MessageBoxAsyncState _state;

    /// <summary>Initializes static members of the <see cref="MessageBoxAsync" /> class.</summary>
    static MessageBoxAsync()
    {
        ButtonsPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(Buttons),
            typeof(ObservableCollection<Button>),
            typeof(MessageBoxAsync),
            new(null));
        ButtonsProperty = ButtonsPropertyKey.DependencyProperty;
    }

    /// <summary>Initializes a new instance of the <see cref="MessageBoxAsync"/> class.</summary>
    public MessageBoxAsync()
    {
        InitializeComponent();
        Visibility = Visibility.Collapsed;
        _closeOkCommand = ReactiveCommand.Create(() => Choose(MessageBoxResult.OK));
        CloseTrueCommand = ReactiveCommand.Create(() => Choose(MessageBoxResult.Yes));
        CloseFalseCommand = ReactiveCommand.Create(() => Choose(MessageBoxResult.No));
        CloseCommand = ReactiveCommand.Create(() => Choose(MessageBoxResult.Cancel));
        _custom0Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom0));
        _custom1Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom1));
        _custom2Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom2));
        _custom3Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom3));
        _custom4Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom4));
        _custom5Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom5));
        _custom6Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom6));
        _custom7Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom7));
        _custom8Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom8));
        _custom9Command = ReactiveCommand.Create(() => Choose(CustomMessageBoxResult.Custom9));

        SetValue(ButtonsPropertyKey, new ObservableCollection<Button>([CloseButton]));
        ButtonsSource.ItemsSource = Buttons;
        Loaded += (_, _) =>
        {
            // Set up magic functions
            this.ListenForMessages(message => MessageBoxShow(message.Message, message.Title, message.Buttons));
            this.ListenForCustomMessages(MessageBoxShow);
        };
    }

    /// <summary>Gets the live collection of buttons displayed by the overlay.</summary>
    public ObservableCollection<Button> Buttons => (ObservableCollection<Button>)GetValue(ButtonsProperty);

    /// <summary>Gets the command that answers the current standard request with Cancel.</summary>
    public ICommand CloseCommand { get; }

    /// <summary>Gets the command that answers the current standard request with No.</summary>
    public ICommand CloseFalseCommand { get; }

    /// <summary>Gets the command that answers the current standard request with Yes.</summary>
    public ICommand CloseTrueCommand { get; }

    /// <summary>Gets the Cancel button, which responds to Escape when shown.</summary>
    public Button CancelButton
    {
        get
        {
            if (_state.CancelButton is null)
            {
                var cancelButton = CreateDialogButton("Cancel", false, true, CloseCommand);
                _state = _state with { CancelButton = cancelButton };
            }

            return _state.CancelButton;
        }
    }

    /// <summary>Gets the default Close button. It reports Cancel.</summary>
    public Button CloseButton
    {
        get
        {
            if (_state.CloseButton is null)
            {
                var closeButton = CreateDialogButton("Close", true, false, CloseCommand);
                _state = _state with { CloseButton = closeButton };
            }

            return _state.CloseButton;
        }
    }

    /// <summary>Gets the default Yes button for questions.</summary>
    public Button YesButton
    {
        get
        {
            if (_state.YesButton is null)
            {
                var yesButton = CreateDialogButton("Yes", true, false, CloseTrueCommand);
                _state = _state with { YesButton = yesButton };
            }

            return _state.YesButton;
        }
    }

    /// <summary>Gets the No button, which can act as the escape action.</summary>
    public Button NoButton
    {
        get
        {
            if (_state.NoButton is null)
            {
                var noButton = CreateDialogButton("No", false, true, CloseFalseCommand);
                _state = _state with { NoButton = noButton };
            }

            return _state.NoButton;
        }
    }

    /// <summary>Gets the default OK button for acknowledgments.</summary>
    public Button OkButton
    {
        get
        {
            if (_state.Okbutton is null)
            {
                var okbutton = CreateDialogButton("Ok", true, false, _closeOkCommand);
                _state = _state with { Okbutton = okbutton };
            }

            return _state.Okbutton;
        }
    }

    /// <summary>Gets the first custom button, which is also the default action.</summary>
    /// <value>Null until a request creates this button.</value>
    public Button? CustomButton0
    {
        get => _state.CustomButton0;
        private set => _state = _state with { CustomButton0 = value };
    }

    /// <summary>Gets the second custom button from the latest request to supply one.</summary>
    public Button? CustomButton1
    {
        get => _state.CustomButton1;
        private set => _state = _state with { CustomButton1 = value };
    }

    /// <summary>Gets the third custom button from the latest request to supply one.</summary>
    public Button? CustomButton2
    {
        get => _state.CustomButton2;
        private set => _state = _state with { CustomButton2 = value };
    }

    /// <summary>Gets the fourth custom button from the latest request to supply one.</summary>
    public Button? CustomButton3
    {
        get => _state.CustomButton3;
        private set => _state = _state with { CustomButton3 = value };
    }

    /// <summary>Gets the fifth custom button from the latest request to supply one.</summary>
    public Button? CustomButton4
    {
        get => _state.CustomButton4;
        private set => _state = _state with { CustomButton4 = value };
    }

    /// <summary>Gets the sixth custom button from the latest request to supply one.</summary>
    public Button? CustomButton5
    {
        get => _state.CustomButton5;
        private set => _state = _state with { CustomButton5 = value };
    }

    /// <summary>Gets the seventh custom button from the latest request to supply one.</summary>
    public Button? CustomButton6
    {
        get => _state.CustomButton6;
        private set => _state = _state with { CustomButton6 = value };
    }

    /// <summary>Gets the eighth custom button from the latest request to supply one.</summary>
    public Button? CustomButton7
    {
        get => _state.CustomButton7;
        private set => _state = _state with { CustomButton7 = value };
    }

    /// <summary>Gets the ninth custom button from the latest request to supply one.</summary>
    public Button? CustomButton8
    {
        get => _state.CustomButton8;
        private set => _state = _state with { CustomButton8 = value };
    }

    /// <summary>Gets the tenth custom button from the latest request to supply one.</summary>
    public Button? CustomButton9
    {
        get => _state.CustomButton9;
        private set => _state = _state with { CustomButton9 = value };
    }

    /// <summary>Creates a message box button with consistent spacing and minimum size.</summary>
    /// <param name="content">The label shown on the button.</param>
    /// <param name="isDefault">True to make this the default action.</param>
    /// <param name="isCancel">True to use this button as the escape action.</param>
    /// <param name="command">The optional command to run when the button is activated.</param>
    /// <returns>The configured button.</returns>
    private static Button CreateDialogButton(string content, bool isDefault, bool isCancel, ICommand? command) =>
        new()
        {
            Content = content,
            Command = command,
            IsDefault = isDefault,
            IsCancel = isCancel,
            MinHeight = DialogButtonMinHeight,
            MinWidth = DialogButtonMinWidth,
            Margin = new(DialogButtonLeftMargin, 0, 0, 0),
        };

    /// <summary>Shows an overlay with custom buttons once the previous message is no longer visible.</summary>
    /// <param name="request">The title, formatted message, and button labels. Only the first ten labels are used.</param>
    /// <returns>A task that supplies the selected custom button result after the overlay hides.</returns>
    /// <exception cref="ArgumentException">The request does not supply any custom buttons.</exception>
    private async Task<CustomMessageBoxResult> MessageBoxShow(CustomMessageBoxRequest request)
    {
        if (request.Buttons.Count == 0)
        {
            throw new ArgumentException("At least one custom button is required.", nameof(request));
        }

        // If message box is already shown wait for it to be actioned
        while (Visibility == Visibility.Visible)
        {
            await Task.Delay(MessagePollingDelayMilliseconds).ConfigureAwait(true);
        }

        // Shown without yielding: a request posted to the dispatcher would let another pass the wait above as well.
        MessageTitle.Text = request.Title;
        MessageContent.Content = new BBCodeBlock { BBCode = request.BBCode, Margin = new(0, 0, 0, MessageContentBottomMargin), };
        Buttons.Clear();
        foreach (var button in GetButtons(request.Buttons))
        {
            Buttons.Add(button);
        }

        // Reset the result
        _state = _state with { CustomMessageBoxResult = CustomMessageBoxResult.None };
        Visibility = Visibility.Visible;

        // Wait for response
        var customMessageBoxResult = GetCustomMessageBoxResult();
        while (customMessageBoxResult == CustomMessageBoxResult.None)
        {
            await Task.Delay(MessagePollingDelayMilliseconds).ConfigureAwait(true);
            customMessageBoxResult = GetCustomMessageBoxResult();
        }

        // Hide the message box and return the result.
        await Dispatcher.InvokeAsync(() => Visibility = Visibility.Collapsed);
        return customMessageBoxResult;
    }

    /// <summary>Shows an overlay with standard buttons once the previous message is no longer visible.</summary>
    /// <param name="bbcode">The text. Use BBCode to style the text.</param>
    /// <param name="title">The heading, or an empty string for no heading.</param>
    /// <param name="button">The standard set of buttons. By default, only OK is shown.</param>
    /// <returns>A task that supplies the standard button result after the overlay hides.</returns>
    private async Task<MessageBoxResult> MessageBoxShow(
        string bbcode,
        string title = "",
        MessageBoxButton button = MessageBoxButton.OK)
    {
        // If message box is already shown wait for it to be actioned
        while (Visibility == Visibility.Visible)
        {
            await Task.Delay(MessagePollingDelayMilliseconds).ConfigureAwait(true);
        }

        // Shown without yielding, as for custom buttons.
        var buttons = GetButtons(button);
        MessageTitle.Text = title;
        MessageContent.Content = new BBCodeBlock { BBCode = bbcode, Margin = new(0, 0, 0, MessageContentBottomMargin), };
        Buttons.Clear();
        foreach (var choice in buttons)
        {
            Buttons.Add(choice);
        }

        // Reset the result
        _state = _state with { MessageBoxResult = MessageBoxResult.None };
        Visibility = Visibility.Visible;

        // Wait for response
        var messageBoxResult = GetMessageBoxResult();
        while (messageBoxResult == MessageBoxResult.None)
        {
            await Task.Delay(MessagePollingDelayMilliseconds).ConfigureAwait(true);
            messageBoxResult = GetMessageBoxResult();
        }

        // hide the message box and return result
        await Dispatcher.InvokeAsync(() => Visibility = Visibility.Collapsed);
        return messageBoxResult;
    }

    /// <summary>Creates up to ten custom buttons and sets the first as the default action.</summary>
    /// <param name="buttonLabels">The labels in the order they should appear.</param>
    /// <returns>The buttons in display order, each linked to its corresponding custom result.</returns>
    private List<Button> GetButtons(IReadOnlyList<string> buttonLabels)
    {
        var result = new List<Button>();
        var buttonDefinitions = new CustomButtonSlot[]
        {
            new(_custom0Command, button => CustomButton0 = button),
            new(_custom1Command, button => CustomButton1 = button),
            new(_custom2Command, button => CustomButton2 = button),
            new(_custom3Command, button => CustomButton3 = button),
            new(_custom4Command, button => CustomButton4 = button),
            new(_custom5Command, button => CustomButton5 = button),
            new(_custom6Command, button => CustomButton6 = button),
            new(_custom7Command, button => CustomButton7 = button),
            new(_custom8Command, button => CustomButton8 = button),
            new(_custom9Command, button => CustomButton9 = button),
        };

        for (var index = 0; index < Math.Min(buttonLabels.Count, buttonDefinitions.Length); index++)
        {
            var slot = buttonDefinitions[index];
            var button = CreateDialogButton(buttonLabels[index], result.Count == 0, false, slot.Command);
            slot.Assign(button);
            result.Add(button);
        }

        return result;
    }

    /// <summary>Selects the reusable buttons for a standard message request.</summary>
    /// <param name="button">The set of buttons requested by the caller.</param>
    /// <returns>The buttons in display order.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The requested button set is not supported.</exception>
    private List<Button> GetButtons(MessageBoxButton button) =>
        button switch
        {
            MessageBoxButton.OK => [OkButton],
            MessageBoxButton.OKCancel => [OkButton, CancelButton],
            MessageBoxButton.YesNo => [YesButton, NoButton],
            MessageBoxButton.YesNoCancel => [YesButton, NoButton, CancelButton],
            _ => throw new ArgumentOutOfRangeException(nameof(button), button, null),
        };

    /// <summary>Gets the current custom message box result.</summary>
    /// <returns>The current custom message box result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private CustomMessageBoxResult GetCustomMessageBoxResult() => _state.CustomMessageBoxResult;

    /// <summary>Gets the current message box result.</summary>
    /// <returns>The current message box result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private MessageBoxResult GetMessageBoxResult() => _state.MessageBoxResult;

    /// <summary>Records the answer a standard button gives.</summary>
    /// <param name="result">The answer.</param>
    /// <returns>The answer, which the command publishes.</returns>
    private MessageBoxResult Choose(MessageBoxResult result)
    {
        _state = _state with { MessageBoxResult = result };
        return result;
    }

    /// <summary>Records the answer a custom button gives.</summary>
    /// <param name="result">The answer.</param>
    /// <returns>The answer, which the command publishes.</returns>
    private CustomMessageBoxResult Choose(CustomMessageBoxResult result)
    {
        _state = _state with { CustomMessageBoxResult = result };
        return result;
    }
}
