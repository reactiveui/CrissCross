// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows the title, the message and the buttons of a <see cref="MessageBox"/>.</summary>
/// <remarks>A <see cref="MessageBox"/> creates its own root. Style this type to change how all message boxes look.</remarks>
[TemplatePart(Name = DialogButtons.PrimaryPart, Type = typeof(Button))]
[TemplatePart(Name = DialogButtons.SecondaryPart, Type = typeof(Button))]
[TemplatePart(Name = DialogButtons.ClosePart, Type = typeof(Button))]
[TemplatePart(Name = TitlePart, Type = typeof(FrameworkElement))]
[DebuggerDisplay("MessageBoxChrome: {Title}")]
public partial class MessageBoxChrome : ContentControl, IWindowChrome
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(MessageBoxChrome),
        new(string.Empty));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(MessageBoxChrome),
        new(null));

    /// <summary>The name of the title in the template.</summary>
    private const string TitlePart = "PART_Title";

    /// <summary>The values that change.</summary>
    private MessageBoxChromeState _state;

    /// <summary>Initializes a new instance of the <see cref="MessageBoxChrome"/> class.</summary>
    public MessageBoxChrome() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(MessageBoxChrome));

    /// <inheritdoc/>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets the command that takes the clicked button and closes the message box.</summary>
    public IReactiveCommand? TemplateButtonCommand
    {
        get => (IReactiveCommand?)GetValue(TemplateButtonCommandProperty);
        internal set => SetValue(TemplateButtonCommandProperty, value);
    }

    /// <summary>Gets a value indicating whether the primary button is shown.</summary>
    private bool HasPrimaryButton => DialogButtons.IsShown(IsPrimaryButtonEnabled, PrimaryButtonText);

    /// <inheritdoc/>
    ContentControl IWindowChrome.Element => this;

    /// <summary>Gets the message box button for a button of the template.</summary>
    /// <param name="button">The button of the template.</param>
    /// <returns>The message box button.</returns>
    internal static MessageBoxButton GetButton(ContentDialogButton button) => button switch
    {
        ContentDialogButton.Primary => MessageBoxButton.Primary,
        ContentDialogButton.Secondary => MessageBoxButton.Secondary,
        _ => MessageBoxButton.Close,
    };

    /// <summary>Presses the button of the message box that a key stands for.</summary>
    /// <param name="chrome">The root of the message box.</param>
    /// <param name="key">The key.</param>
    /// <param name="handled">Whether the key was already used.</param>
    /// <returns><see langword="true"/> when a button was pressed.</returns>
    internal static bool HandleKey(MessageBoxChrome chrome, Windows.System.VirtualKey key, bool handled)
    {
        if (handled)
        {
            return false;
        }

        if (key == Windows.System.VirtualKey.Enter && chrome.HasPrimaryButton)
        {
            chrome.RunButtonCommand(ContentDialogButton.Primary);
            return true;
        }

        if (key != Windows.System.VirtualKey.Escape)
        {
            return false;
        }

        chrome.RunButtonCommand(ContentDialogButton.Close);
        return true;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state.Buttons?.Detach();
        DialogButtons? buttons = new(GetTemplateChild, RunButtonCommand);
        _state = _state with { Buttons = buttons };
        _state.Buttons.Attach();
        UpdateButtons();
    }

    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    protected override void OnKeyDown(KeyRoutedEventArgs e)
    {
        base.OnKeyDown(e);
        e.Handled |= HandleKey(this, e.Key, e.Handled);
    }

    /// <summary>The metadata of a property the footer buttons depend on.</summary>
    /// <param name="value">The default.</param>
    /// <returns>New metadata that updates the buttons on a change.</returns>
    private static PropertyMetadata ButtonMetadata(object value) =>
        new(value, static (d, _) => ((MessageBoxChrome)d).UpdateButtons());

    /// <summary>Runs the command with the clicked button.</summary>
    /// <param name="button">The clicked button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RunButtonCommand(ContentDialogButton button) =>
        (TemplateButtonCommand as ICommand)?.Execute(GetButton(button));

    /// <summary>Shows or hides the title and the buttons.</summary>
    private void UpdateButtons()
    {
        if (GetTemplateChild(TitlePart) is FrameworkElement title)
        {
            title.Visibility = ShowTitle ? Visibility.Visible : Visibility.Collapsed;
        }

        _state.Buttons?.Update(HasPrimaryButton, DialogButtons.IsShown(IsSecondaryButtonEnabled, SecondaryButtonText));
    }
}
