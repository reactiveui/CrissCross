// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a short app notification near the bottom of its window.</summary>
[DebuggerDisplay("Snackbar: {Title}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class Snackbar : ContentControl, IAppearanceControl, IIconControl
{
    /// <summary>How long a message stays on screen when no time is given, in seconds.</summary>
    private const int DefaultTimeoutSeconds = 2;

    /// <summary>The values that change.</summary>
    private SnackbarState _state;

    /// <summary>Initializes a new instance of the <see cref="Snackbar" /> class.</summary>
    /// <param name="presenter">The presenter that schedules and displays this notification.</param>
    public Snackbar(SnackbarPresenter presenter)
    {
        ArgumentExceptionHelper.ThrowIfNull(presenter);

        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(Snackbar));
        Presenter = presenter;
        SlideTransform = new();

        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create(Hide));
    }

    /// <summary>Occurs when the snackbar is hidden.</summary>
    public event EventHandler<RoutedEventArgs>? Closed;

    /// <summary>Occurs when the snackbar is shown.</summary>
    public event EventHandler<RoutedEventArgs>? Opened;

    /// <summary>Gets or sets a value indicating whether the notification is shown.</summary>
    public bool IsShown
    {
        get => (bool)GetValue(IsShownProperty);
        set => SetValue(IsShownProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets how long the notification is shown. The default is two seconds.</summary>
    public TimeSpan Timeout
    {
        get => (TimeSpan)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, SnackbarTimeout.Check(value));
    }

    /// <summary>Adds this notification to the presenter's queue.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public virtual void Show() => Show(false);

    /// <summary>Adds this notification to the presenter's queue.</summary>
    /// <returns>A task that ends once the notification is queued, not when it is shown.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public virtual Task ShowAsync() => ShowAsync(false);

    /// <summary>Queues the notification or displays it before resuming the queue.</summary>
    /// <param name="immediately"><c>true</c> to replace the current notification; otherwise, <c>false</c> to queue.</param>
    /// <returns>A task that ends after queueing, or after immediate display and subsequent queue processing.</returns>
    public virtual async Task ShowAsync(bool immediately)
    {
        if (immediately)
        {
            await Presenter.ImmediatelyDisplay(this).ConfigureAwait(true);
        }
        else
        {
            Presenter.AddToQue(this);
        }
    }

    /// <summary>Gets the resource key of a brush in an appearance.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="property">The brush property.</param>
    /// <returns>The key, or <see langword="null"/> when the appearance keeps the brush of the style.</returns>
    internal static string? GetBrushKey(ControlAppearance appearance, DependencyProperty property)
    {
        var isBackground = property == BackgroundProperty;
        var isTitle = property == ForegroundProperty;
        if (appearance == ControlAppearance.Secondary || (appearance == ControlAppearance.Transparent && !isBackground))
        {
            return null;
        }

        return appearance switch
        {
            ControlAppearance.Primary when isBackground => "SystemAccentColorSecondaryBrush",
            ControlAppearance.Primary => isTitle ? "TextOnAccentFillColorPrimaryBrush" : "TextOnAccentFillColorSecondaryBrush",
            _ when isBackground => $"SnackBarAppearance{appearance}Background",
            ControlAppearance.Light => isTitle ? "SnackBarAppearanceLightForeground" : "SnackBarAppearanceLightContentForeground",

            // The colored appearances share the light text of the dark appearance.
            _ => isTitle ? "SnackBarAppearanceDarkForeground" : "SnackBarAppearanceDarkContentForeground",
        };
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
        if (!IsShown)
        {
            return;
        }

        _ = VisualStateManager.GoToState(this, "Shown", false);
    }

    /// <summary>Raises <see cref="Opened"/>.</summary>
    protected virtual void OnOpened() => Opened?.Invoke(this, new());

    /// <summary>Raises <see cref="Closed"/>.</summary>
    protected virtual void OnClosed() => Closed?.Invoke(this, new());

    /// <summary>The default and the change callback of <see cref="IsCloseButtonEnabled"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsCloseButtonEnabledMetadata() =>
        new(true, static (d, _) => ((Snackbar)d).UpdateStates());

    /// <summary>The default and the change callback of <see cref="SlideTransform"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata SlideTransformMetadata() =>
        new(null);

    /// <summary>The default and the change callback of <see cref="IsShown"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsShownMetadata() =>
        new(false, static (d, e) => ((Snackbar)d).OnIsShownChanged((bool)e.NewValue));

    /// <summary>The default and the change callback of <see cref="Timeout"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata TimeoutMetadata() =>
        new(TimeSpan.FromSeconds(DefaultTimeoutSeconds));

    /// <summary>The default and the change callback of <see cref="Icon"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IconMetadata() =>
        new(null, static (d, _) => ((Snackbar)d).UpdateStates());

    /// <summary>The default and the change callback of <see cref="Appearance"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata AppearanceMetadata() =>
        new(ControlAppearance.Secondary, static (d, e) => ((Snackbar)d).GetBrushes().Apply((ControlAppearance)e.NewValue));

    /// <summary>The default and the change callback of <see cref="ContentForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata ContentForegroundMetadata() =>
        SlideTransformMetadata();

    /// <summary>Gets the brushes of this snackbar, which are made on first use.</summary>
    /// <returns>The brushes.</returns>
    private AppearanceBrushes GetBrushes()
    {
        if (_state.Brushes is { } existing)
        {
            return existing;
        }

        var brushes = new AppearanceBrushes(this, GetBrushKey, BackgroundProperty, ForegroundProperty, ContentForegroundProperty);
        _state = _state with { Brushes = brushes };
        return brushes;
    }

    /// <summary>Starts the slide animation and raises the matching event.</summary>
    /// <param name="isShown">Whether the notification is shown.</param>
    private void OnIsShownChanged(bool isShown)
    {
        _ = VisualStateManager.GoToState(this, isShown ? "Shown" : "Hidden", true);
        if (isShown)
        {
            OnOpened();
            return;
        }

        OnClosed();
    }

    /// <summary>Shows or hides the icon and the close button.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, Icon is null ? IconStates.NoIcon : IconStates.IconAndContent, false);
        _ = VisualStateManager.GoToState(this, IsCloseButtonEnabled ? "CloseButtonVisible" : "CloseButtonCollapsed", false);
    }
}
