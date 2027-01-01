// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a short app notification near the bottom of its window.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class Snackbar : ContentControl, IAppearanceControl, IIconControl
{
    /// <summary>Property for <see cref="Opened"/>.</summary>
    public static readonly RoutedEvent OpenedEvent = EventManager.RegisterRoutedEvent(
        nameof(Opened),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(Snackbar));

    /// <summary>Property for <see cref="Closed"/>.</summary>
    public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent(
        nameof(Closed),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(Snackbar));

    /// <summary>How long a message stays on screen when no time is given, in seconds.</summary>
    private const int DefaultTimeoutSeconds = 2;

    /// <summary>Initializes a new instance of the <see cref="Snackbar" /> class.</summary>
    /// <param name="presenter">The presenter that schedules and displays this notification.</param>
    public Snackbar(SnackbarPresenter presenter)
    {
        Presenter = presenter;

        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create(Hide));
    }

    /// <summary>Occurs when the snackbar is about to close.</summary>
    public event EventHandler<RoutedEventArgs> Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    /// <summary>Occurs when the snackbar is about to open.</summary>
    public event EventHandler<RoutedEventArgs> Opened
    {
        add => AddHandler(OpenedEvent, value);
        remove => RemoveHandler(OpenedEvent, value);
    }

    /// <summary>Gets or sets a value indicating whether the notification is shown.</summary>
    /// <remarks>Setting the CLR property raises the matching event. Setting the dependency property directly does not.</remarks>
    public bool IsShown
    {
        get => (bool)GetValue(IsShownProperty);
        set
        {
            SetValue(IsShownProperty, BooleanBoxes.Of(value));

            if (value)
            {
                OnOpened();
            }
            else
            {
                OnClosed();
            }
        }
    }

    /// <summary>Gets or sets how long the notification is shown. The default is two seconds.</summary>
    /// <value>Zero or more, or <c>Timeout.InfiniteTimeSpan</c> to show it until it is closed.</value>
    /// <exception cref="ArgumentOutOfRangeException">The time is negative and not infinite, or too long to wait for.</exception>
    public TimeSpan Timeout
    {
        get => (TimeSpan)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Adds this notification to the presenter's queue.</summary>
    public virtual void Show() => Show(false);

    /// <summary>Adds this notification to the presenter's queue.</summary>
    /// <returns>A task that ends once the notification is queued, not when it is shown.</returns>
    public virtual Task ShowAsync() => ShowAsync(false);

    /// <summary>Queues the notification or displays it before resuming the queue.</summary>
    /// <param name="immediately"><c>true</c> to replace the current notification; otherwise, <c>false</c> to queue.</param>
    /// <returns>A task that ends after queueing, or after immediate display and subsequent queue processing.</returns>
    public virtual async Task ShowAsync(bool immediately)
    {
        if (immediately)
        {
            await Presenter.ImmediatelyDisplay(this);
        }
        else
        {
            Presenter.AddToQue(this);
        }
    }

    /// <summary>Shows or hides on behalf of the presenter, keeping bindings, and raises the matching event.</summary>
    /// <param name="shown">True when the snackbar is being shown.</param>
    internal void SetShownByPresenter(bool shown)
    {
        if (IsShown == shown)
        {
            return;
        }

        SetCurrentValue(IsShownProperty, BooleanBoxes.Of(shown));
        if (shown)
        {
            OnOpened();
        }
        else
        {
            OnClosed();
        }
    }

    /// <summary>This virtual method is called when Snackbar is opening and it raises the Opened event.</summary>
    protected virtual void OnOpened() => RaiseEvent(new(OpenedEvent, this));

    /// <summary>This virtual method is called when Snackbar is closing and it raises the Closed event.</summary>
    protected virtual void OnClosed() => RaiseEvent(new(ClosedEvent, this));

    /// <summary>The default and the change callback of <see cref="IsCloseButtonEnabled"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsCloseButtonEnabledMetadata() =>
        new(true);

    /// <summary>The default and the change callback of <see cref="SlideTransform"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata SlideTransformMetadata() =>
        new(new TranslateTransform());

    /// <summary>The default and the change callback of <see cref="IsShown"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsShownMetadata() =>
        new(false);

    /// <summary>The default and the change callback of <see cref="Timeout"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata TimeoutMetadata() =>
        new(TimeSpan.FromSeconds(DefaultTimeoutSeconds), null, static (_, value) => SnackbarTimeout.Check((TimeSpan)value));

    /// <summary>The default and the change callback of <see cref="Icon"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IconMetadata() =>
        new(null, null, IconSourceElementConverter.ConvertToIconElement);

    /// <summary>The default and the change callback of <see cref="Appearance"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata AppearanceMetadata() =>
        new(ControlAppearance.Secondary);

    /// <summary>The default and the change callback of <see cref="ContentForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static FrameworkPropertyMetadata ContentForegroundMetadata() =>
        new(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits);
}
