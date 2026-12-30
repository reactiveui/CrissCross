// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a message in a WPF window and reports which button closed it.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(MessageBox), "MessageBox.bmp")]
[DebuggerDisplay("{ToString(),nq}")]
public partial class MessageBox : System.Windows.Window
{
    /// <summary>Identifies the <see cref="TemplateButtonCommand"/> dependency property.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(MessageBox),
        new(null));

    /// <summary>Divisor used to calculate centered window offsets.</summary>
    private const double CenterOffsetDivisor = 2.0;

    /// <summary>Multiplier used to apply symmetric horizontal margins.</summary>
    private const double HorizontalMarginMultiplier = 2.0;

    /// <summary>The space between the content and each side of the window.</summary>
    private const double HorizontalMargin = 12.0;

    /// <summary>The values that change while the instance is in use.</summary>
    private MessageBoxState _state;

    /// <summary>Initializes a new instance of the <see cref="MessageBox"/> class.</summary>
    /// <remarks>The window starts as topmost. Show it with one of the asynchronous dialog methods.</remarks>
    public MessageBox()
    {
        Topmost = true;
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<MessageBoxButton>(OnButtonClick));

        PreviewMouseDoubleClick += static (_, args) => args.Handled = true;

        Loaded += static (sender, _) =>
        {
            ((MessageBox)sender).OnLoaded();
        };
    }

    /// <summary>Gets the command that accepts a footer button selection and closes the window.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets or sets the completion source for the current message box result.</summary>
    protected TaskCompletionSource<MessageBoxResult>? Tcs
    {
        get => _state.Tcs;
        set => _state = _state with { Tcs = value };
    }

    /// <summary>Prevents bypassing the asynchronous message-box workflow.</summary>
    /// <exception cref="InvalidOperationException">Use <see cref="ShowDialogAsync(bool, CancellationToken)" />
    /// instead.</exception>
    public new void Show() => throw new InvalidOperationException($"Use {nameof(ShowDialogAsync)} instead");

    /// <summary>Prevents bypassing the asynchronous message-box workflow.</summary>
    /// <returns>This method does not return.</returns>
    /// <exception cref="InvalidOperationException">Use <see cref="ShowDialogAsync(bool, CancellationToken)" />
    /// instead.</exception>
    public new bool? ShowDialog() => throw new InvalidOperationException($"Use {nameof(ShowDialogAsync)} instead");

    /// <summary>Prevents closing the message box without a result.</summary>
    /// <exception cref="InvalidOperationException">Close through the message-box result workflow instead.</exception>
    public new void Close() =>
        throw new InvalidOperationException($"Use {nameof(Close)} with MessageBoxResult instead");

    /// <summary>Displays the message box as a modal window.</summary>
    /// <returns>A task that supplies the selected result, or none if the window closes without a selection.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<MessageBoxResult> ShowDialogAsync() => ShowDialogAsync(true, CancellationToken.None);

    /// <summary>Shows the message box and waits for its result.</summary>
    /// <param name="showAsDialog">True to block interaction with other windows until the box closes. False to keep them available.</param>
    /// <returns>A task that supplies the selected result, or none if the window closes without a selection.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<MessageBoxResult> ShowDialogAsync(bool showAsDialog) =>
        ShowDialogAsync(showAsDialog, CancellationToken.None);

    /// <summary>Shows the message box and lets the caller cancel the wait for a result.</summary>
    /// <param name="showAsDialog">True to show a modal window. False to keep other windows available.</param>
    /// <param name="cancellationToken">A token that cancels the result task without closing the window.</param>
    /// <returns>A task that supplies the selected result, or none if the window closes without a selection.</returns>
    /// <exception cref="OperationCanceledException">The caller cancels the wait for the result.</exception>
    /// <remarks>In modal mode, WPF does not return from showing the window until it closes.</remarks>
    public async Task<MessageBoxResult> ShowDialogAsync(bool showAsDialog, CancellationToken cancellationToken)
    {
        // A caller that has already given up must not get a window that stays open with nobody waiting.
        cancellationToken.ThrowIfCancellationRequested();

        var completion = new TaskCompletionSource<MessageBoxResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        _state = _state with { Tcs = completion };
        var tokenRegistration = cancellationToken.UnsafeRegister(
            o => _state.Tcs.TrySetCanceled((CancellationToken)o!),
            cancellationToken);

        try
        {
            RemoveTitleBarAndApplyMica();

            if (showAsDialog)
            {
                _ = base.ShowDialog();
            }
            else
            {
                base.Show();
            }

            return await _state.Tcs.Task;
        }
        finally
        {
            await tokenRegistration.DisposeAsync();
        }
    }

    /// <summary>Checks whether an owner has position and size information for centering.</summary>
    /// <param name="owner">The owner, or null when there is none.</param>
    /// <returns>True when the owner's position is known and it has a presentation source or explicit dimensions.</returns>
    /// <remarks>Based on WPF's check at https://source.dot.net/#PresentationFramework/System/Windows/Window.cs,e679e433777b21b8.</remarks>
    internal static bool CanCenterOver(System.Windows.Window? owner) =>
        owner is not null
        && (PresentationSource.FromVisual(owner) is not null
            || (!double.IsNaN(owner.Width) && !double.IsNaN(owner.Height)))
        && !double.IsNaN(owner.Left)
        && !double.IsNaN(owner.Top);

    /// <summary>Fits the message box to its contents and centers it when it loads.</summary>
    protected virtual void OnLoaded()
    {
        var rootElement = (UIElement)GetVisualChild(0)!;

        ResizeToContentSize(rootElement);

        // A box that asked for its owner goes to the screen instead while the owner has no normal position.
        if (WindowStartupLocation == WindowStartupLocation.CenterOwner && CanCenterOver(Owner) && Owner.WindowState == WindowState.Normal)
        {
            CenterWindowOnOwner();
            return;
        }

        CenterWindowOnScreen();
    }

    /// <summary>Resizes the MessageBox to fit the content's size, including margins.</summary>
    /// <param name="rootElement">The root element of the MessageBox.</param>
    protected virtual void ResizeToContentSize(UIElement rootElement)
    {
        if (rootElement is null)
        {
            return;
        }

        var desiredSize = rootElement.DesiredSize;

        // left and right margin
        const double margin = HorizontalMargin * HorizontalMarginMultiplier;

        SetCurrentValue(WidthProperty, desiredSize.Width + margin);
        SetCurrentValue(HeightProperty, desiredSize.Height);

        ResizeWidth(rootElement);
        ResizeHeight(rootElement);
    }

    /// <summary>Reports no selection if the window closes without a button result.</summary>
    /// <param name="e">The closing event data. If a handler cancels closing, the result stays unchanged.</param>
    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);

        if (e?.Cancel == true)
        {
            return;
        }

        _ = _state.Tcs?.TrySetResult(MessageBoxResult.None);
    }

    /// <summary>Centers the window within the primary screen.</summary>
    protected virtual void CenterWindowOnScreen()
    {
        var screenWidth = SystemParameters.PrimaryScreenWidth;
        var screenHeight = SystemParameters.PrimaryScreenHeight;

        SetCurrentValue(LeftProperty, (screenWidth / CenterOffsetDivisor) - (Width / CenterOffsetDivisor));
        SetCurrentValue(TopProperty, (screenHeight / CenterOffsetDivisor) - (Height / CenterOffsetDivisor));
    }

    /// <summary>Completes the result for the selected button, then asks WPF to close the window.</summary>
    /// <param name="button">The selected button. The close button produces no selection.</param>
    protected virtual void OnButtonClick(MessageBoxButton button)
    {
        var result = button switch
        {
            MessageBoxButton.Primary => MessageBoxResult.Primary,
            MessageBoxButton.Secondary => MessageBoxResult.Secondary,
            _ => MessageBoxResult.None,
        };

        _ = _state.Tcs?.TrySetResult(result);
        base.Close();
    }

    /// <summary>The metadata of a property the footer buttons depend on.</summary>
    /// <param name="value">The default.</param>
    /// <returns>New metadata.</returns>
    private static PropertyMetadata ButtonMetadata(object value) => new(value);

    /// <summary>Centers the message box inside its owner's bounds.</summary>
    private void CenterWindowOnOwner()
    {
        var left = Owner.Left + ((Owner.Width - Width) / CenterOffsetDivisor);
        var top = Owner.Top + ((Owner.Height - Height) / CenterOffsetDivisor);

        SetCurrentValue(LeftProperty, left);
        SetCurrentValue(TopProperty, top);
    }

    /// <summary>Requests removal of the standard title bar contents and applies the Mica system backdrop.</summary>
    private void RemoveTitleBarAndApplyMica()
    {
        _ = UnsafeNativeMethods.RemoveWindowTitlebarContents(this);
        _ = WindowBackdrop.ApplyBackdrop(this, WindowBackdropType.Mica);
    }

    /// <summary>Reduces the width to its limit and measures the height of the reflowed content.</summary>
    /// <param name="element">The template root to lay out at the new width.</param>
    private void ResizeWidth(UIElement element)
    {
        if (Width <= MaxWidth)
        {
            return;
        }

        SetCurrentValue(WidthProperty, MaxWidth);
        element.UpdateLayout();

        SetCurrentValue(HeightProperty, element.DesiredSize.Height);

        if (Height <= MaxHeight)
        {
            return;
        }

        SetCurrentValue(MaxHeightProperty, Height);
    }

    /// <summary>Reduces the height to its limit and measures the width of the reflowed content.</summary>
    /// <param name="element">The template root to lay out at the new height.</param>
    private void ResizeHeight(UIElement element)
    {
        if (Height <= MaxHeight)
        {
            return;
        }

        SetCurrentValue(HeightProperty, MaxHeight);
        element.UpdateLayout();

        SetCurrentValue(WidthProperty, element.DesiredSize.Width + (HorizontalMargin * HorizontalMarginMultiplier));

        if (Width <= MaxWidth)
        {
            return;
        }

        SetCurrentValue(MaxWidthProperty, Width);
    }
}
