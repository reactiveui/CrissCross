// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a dialog over part of a WinUI window without opening a separate window.</summary>
/// <remarks>Give the dialog a content presenter to host it. When the dialog closes, the presenter is cleared rather than restored to its prior content.</remarks>
/// <example>
/// <code lang="xml">
/// &lt;ContentPresenter x:Name="RootContentDialogPresenter" Grid.Row="0" /&gt;
/// </code>
/// <code lang="csharp">
/// var contentDialog = new ContentDialog(RootContentDialogPresenter);
/// contentDialog.SetValue(ContentDialog.TitleProperty, "Hello World");
/// contentDialog.SetValue(ContentControl.ContentProperty, "This is a message");
/// contentDialog.SetValue(ContentDialog.CloseButtonTextProperty, "Close this dialog");
/// await contentDialog.ShowAsync(cancellationToken);
/// </code>
/// <code lang="csharp">
/// using CrissCross.WinUI.UI.Extensions;
/// var contentDialogService = new ContentDialogService();
/// contentDialogService.SetContentPresenter(RootContentDialogPresenter);
/// await contentDialogService.ShowSimpleDialogAsync(
///     new SimpleContentDialogCreateOptions
///     {
///         Title = "Save changes?",
///         Content = "Choose what to do with your changes.",
///         PrimaryButtonText = "Save",
///         SecondaryButtonText = "Discard",
///         CloseButtonText = "Cancel"
///     },
///     cancellationToken);
/// </code>
/// </example>
[TemplatePart(Name = DialogButtons.PrimaryPart, Type = typeof(Button))]
[TemplatePart(Name = DialogButtons.SecondaryPart, Type = typeof(Button))]
[TemplatePart(Name = DialogButtons.ClosePart, Type = typeof(Button))]
[TemplatePart(Name = SmokePart, Type = typeof(UIElement))]
[TemplatePart(Name = DialogPart, Type = typeof(FrameworkElement))]
[TemplatePart(Name = FooterPart, Type = typeof(FrameworkElement))]
[DebuggerDisplay("ContentDialog: {Title}")]
public partial class ContentDialog : ContentControl
{
    /// <summary>Property for <see cref="DialogMargin"/>.</summary>
    public static readonly DependencyProperty DialogMarginProperty = DependencyProperty.Register(
        nameof(DialogMargin),
        typeof(Thickness),
        typeof(ContentDialog),
        new(default(Thickness)));

    /// <summary>The name of the element that darkens the window in the template.</summary>
    private const string SmokePart = "PART_Smoke";

    /// <summary>The name of the dialog body in the template.</summary>
    private const string DialogPart = "PART_Dialog";

    /// <summary>The name of the footer in the template.</summary>
    private const string FooterPart = "PART_Footer";

    /// <summary>Initializes a new instance of the <see cref="ContentDialog"/> class.</summary>
    public ContentDialog()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(ContentDialog));
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<ContentDialogButton>(OnButtonClick));
        Loaded += static (sender, _) => ((ContentDialog)sender).OnLoaded();
    }

    /// <summary>Initializes a new instance of the <see cref="ContentDialog"/> class.</summary>
    /// <param name="contentPresenter">The presenter that shows the dialog.</param>
    public ContentDialog(ContentPresenter contentPresenter)
        : this() => ContentPresenter = contentPresenter;

    /// <summary>Occurs when the dialog is shown.</summary>
    public event EventHandler<RoutedEventArgs>? Opened;

    /// <summary>Occurs before the dialog closes. A handler can keep it open.</summary>
    public event EventHandler<ContentDialogClosingEventArgs>? Closing;

    /// <summary>Occurs when the dialog is closed.</summary>
    public event EventHandler<ContentDialogClosedEventArgs>? Closed;

    /// <summary>Occurs when a button of the dialog is clicked, before the dialog closes.</summary>
    public event EventHandler<ContentDialogButtonClickEventArgs>? ButtonClicked;

    /// <summary>Gets the width of the dialog body on screen.</summary>
    public double DialogWidth
    {
        get => (double)GetValue(DialogWidthProperty);
        private set => SetValue(DialogWidthProperty, value);
    }

    /// <summary>Gets the height of the dialog body on screen.</summary>
    public double DialogHeight
    {
        get => (double)GetValue(DialogHeightProperty);
        private set => SetValue(DialogHeightProperty, value);
    }

    /// <summary>Gets or sets the completion source for the current show operation.</summary>
    protected TaskCompletionSource<ContentDialogResult>? Tcs { get; set; }

    /// <summary>Gets a value indicating whether the footer has a primary button.</summary>
    private bool HasPrimaryButton => DialogButtons.IsShown(IsPrimaryButtonEnabled, PrimaryButtonText);

    /// <summary>Gets a value indicating whether the footer has a secondary button.</summary>
    private bool HasSecondaryButton => DialogButtons.IsShown(IsSecondaryButtonEnabled, SecondaryButtonText);

    /// <summary>Shows the dialog until a close request succeeds or the caller cancels it.</summary>
    /// <param name="cancellationToken">Cancels the wait and removes the dialog from the presenter.</param>
    /// <returns>A task that supplies the result of the successful close request.</returns>
    /// <exception cref="InvalidOperationException">The dialog has no presenter or is already open.</exception>
    /// <exception cref="OperationCanceledException">The caller cancels the operation. <see cref="Closed"/> then reports no result.</exception>
    public async Task<ContentDialogResult> ShowAsync(CancellationToken cancellationToken)
    {
        if (ContentPresenter is not { } presenter)
        {
            throw new InvalidOperationException("ContentPresenter is not set");
        }

        if (Tcs is { Task.IsCompleted: false })
        {
            throw new InvalidOperationException("The dialog is already open.");
        }

        var completion = new TaskCompletionSource<ContentDialogResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        Tcs = completion;
        var registration = cancellationToken.UnsafeRegister(
            static (state, token) => ((TaskCompletionSource<ContentDialogResult>)state!).TrySetCanceled(token),
            completion);
        var result = ContentDialogResult.None;

        try
        {
            presenter.Content = this;
            result = await completion.Task.ConfigureAwait(true);

            return result;
        }
        finally
        {
            await registration.DisposeAsync().ConfigureAwait(true);
            if (ReferenceEquals(presenter.Content, this))
            {
                presenter.Content = null;
            }

            OnClosed(result);
        }
    }

    /// <summary>Requests to close the dialog. A handler of <see cref="Closing"/> can keep it open.</summary>
    /// <param name="result">The result to return to the caller if the request succeeds.</param>
    public virtual void Hide(ContentDialogResult result)
    {
        var closing = new ContentDialogClosingEventArgs { Result = result };
        Closing?.Invoke(this, closing);
        if (closing.Cancel)
        {
            return;
        }

        _ = Tcs?.TrySetResult(result);
    }

    /// <summary>Gets the result for a button.</summary>
    /// <param name="button">The button.</param>
    /// <returns>The result. The close button has none.</returns>
    internal static ContentDialogResult GetResult(ContentDialogButton button) => button switch
    {
        ContentDialogButton.Primary => ContentDialogResult.Primary,
        ContentDialogButton.Secondary => ContentDialogResult.Secondary,
        _ => ContentDialogResult.None,
    };

    /// <summary>Presses the button of the dialog that a key stands for.</summary>
    /// <param name="dialog">The dialog.</param>
    /// <param name="key">The key.</param>
    /// <param name="handled">Whether the key was already used.</param>
    /// <returns><see langword="true"/> when a button was pressed.</returns>
    internal static bool HandleKey(ContentDialog dialog, VirtualKey key, bool handled)
    {
        var button = ContentDialogKeys.ButtonFor(
            key,
            handled,
            dialog.DefaultButton,
            new(dialog.IsFooterVisible, dialog.HasPrimaryButton, dialog.HasSecondaryButton));
        return ContentDialogKeys.Press(button, dialog.OnButtonClick);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state.Buttons?.Detach();
        DialogButtons? buttons = new(GetTemplateChild, RunButtonCommand);
        _state = _state with { Buttons = buttons };
        _state.Buttons.Attach();

        if (_state.Dialog is not null)
        {
            _state.Dialog.SizeChanged -= OnDialogSizeChanged;
        }

        _state = _state with { Dialog = GetTemplateChild(DialogPart) as FrameworkElement };
        if (_state.Dialog is not null)
        {
            _state.Dialog.SizeChanged += OnDialogSizeChanged;
            if (_state.Dialog.Shadow is ThemeShadow shadow && GetTemplateChild(SmokePart) is UIElement smoke)
            {
                shadow.Receivers.Add(smoke);
            }
        }

        UpdateFooter();
    }

    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    protected override void OnKeyDown(KeyRoutedEventArgs e)
    {
        base.OnKeyDown(e);
        e.Handled |= HandleKey(this, e.Key, e.Handled);
    }

    /// <summary>Raises <see cref="Closed"/> after the dialog left its presenter.</summary>
    /// <param name="result">The result, or none if the caller canceled the dialog.</param>
    protected virtual void OnClosed(ContentDialogResult result) =>
        Closed?.Invoke(this, new() { Result = result });

    /// <summary>Raises <see cref="ButtonClicked"/> and then requests to close with the result of the button.</summary>
    /// <param name="button">The clicked button.</param>
    protected virtual void OnButtonClick(ContentDialogButton button)
    {
        ButtonClicked?.Invoke(this, new() { Button = button });
        Hide(GetResult(button));
    }

    /// <summary>Moves the keyboard focus to the dialog and raises <see cref="Opened"/>.</summary>
    protected virtual void OnLoaded()
    {
        _ = Focus(FocusState.Programmatic);
        Opened?.Invoke(this, new());
    }

    /// <summary>The default and the change callback of <see cref="PrimaryButtonText"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata PrimaryButtonTextMetadata() =>
        new(string.Empty, static (d, _) => ((ContentDialog)d).UpdateFooter());

    /// <summary>The default and the change callback of <see cref="SecondaryButtonText"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata SecondaryButtonTextMetadata() =>
        PrimaryButtonTextMetadata();

    /// <summary>The default and the change callback of <see cref="IsPrimaryButtonEnabled"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsPrimaryButtonEnabledMetadata() =>
        new(true, static (d, _) => ((ContentDialog)d).UpdateFooter());

    /// <summary>The default and the change callback of <see cref="IsSecondaryButtonEnabled"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata IsSecondaryButtonEnabledMetadata() =>
        IsPrimaryButtonEnabledMetadata();

    /// <summary>The default and the change callback of <see cref="IsFooterVisible"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata IsFooterVisibleMetadata() =>
        IsSecondaryButtonEnabledMetadata();

    /// <summary>Runs the command with the clicked button.</summary>
    /// <param name="button">The clicked button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RunButtonCommand(ContentDialogButton button) => (TemplateButtonCommand as ICommand)?.Execute(button);

    /// <summary>Shows or hides the footer and its buttons.</summary>
    private void UpdateFooter()
    {
        if (GetTemplateChild(FooterPart) is FrameworkElement footer)
        {
            footer.Visibility = IsFooterVisible ? Visibility.Visible : Visibility.Collapsed;
        }

        _state.Buttons?.Update(HasPrimaryButton, HasSecondaryButton);
    }

    /// <summary>Records the size of the dialog body.</summary>
    /// <param name="sender">The dialog body.</param>
    /// <param name="e">The new size.</param>
    private void OnDialogSizeChanged(object sender, SizeChangedEventArgs e)
    {
        DialogWidth = e.NewSize.Width;
        DialogHeight = e.NewSize.Height;
    }
}
