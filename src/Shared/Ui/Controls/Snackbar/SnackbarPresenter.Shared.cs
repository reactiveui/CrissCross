// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays notifications one at a time and queues items that are waiting to appear.</summary>
[System.Diagnostics.DebuggerDisplay("SnackbarPresenter: {Queue.Count} waiting")]
public partial class SnackbarPresenter : IDisposable
{
    /// <summary>Identifies <see cref="ResourceLimits"/>, the limits on waiting snackbars.</summary>
    public static readonly DependencyProperty ResourceLimitsProperty = DependencyProperty.Register(
        nameof(ResourceLimits),
        typeof(ControlResourceLimits),
        typeof(SnackbarPresenter),
        new(null));

    /// <summary>Where showing the snackbars has got to. It is only used on the dispatcher thread.</summary>
    private SnackbarPresenterState _state = new(null, Task.CompletedTask, Task.CompletedTask, false, false, new());

    /// <summary>Gets or sets the limit on how many snackbars wait to be shown.</summary>
    /// <value>Null, the default, follows <see cref="ControlResourceLimits.Default"/>.</value>
    public ControlResourceLimits? ResourceLimits
    {
        get => (ControlResourceLimits?)GetValue(ResourceLimitsProperty);
        set => SetValue(ResourceLimitsProperty, value);
    }

    /// <summary>Gets the notifications waiting to be shown, in display order.</summary>
    protected Queue<Snackbar> Queue { get; } = new();

    /// <summary>Gets or sets the cancellation source used to interrupt the current display wait.</summary>
    protected CancellationTokenSource CancellationTokenSource
    {
        get => _state.CancellationTokenSource;
        set => _state = _state with { CancellationTokenSource = value };
    }

    /// <summary>Gets or sets the currently displayed snackbar.</summary>
    private Snackbar? CurrentSnackbar
    {
        get => GetValue(ContentProperty) as Snackbar;
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Adds a snackbar to the queue. It is shown at once if nothing else is on screen.</summary>
    /// <param name="snackbar">The snackbar to add.</param>
    public virtual void AddToQue(Snackbar snackbar)
    {
        ArgumentExceptionHelper.ThrowIfNull(snackbar);

        // A disposed presenter shows nothing, so a queued snackbar would be held for ever.
        if (_state.IsDisposed)
        {
            return;
        }

        // A source that queues faster than the display shows them would otherwise grow the queue without end.
        BoundedQueue.Enqueue(Queue, snackbar, (ResourceLimits ?? ControlResourceLimits.Default).MaximumQueuedMessages);
        if (_state.IsShowing)
        {
            return;
        }

        var allShown = ShowQueuedSnackbars();
        _state = _state with { AllShown = allShown };
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Hides the current snackbar and shows this one next, ahead of the queue. The queue then carries on.</summary>
    /// <param name="snackbar">The snackbar to show. A null value is ignored.</param>
    /// <returns>A task that finishes when this snackbar and the queue have been shown.</returns>
    public virtual async Task ImmediatelyDisplay(Snackbar snackbar)
    {
        if (snackbar is null || _state.IsDisposed)
        {
            return;
        }

        _state = _state with { Next = snackbar };
        if (_state.IsShowing)
        {
            EndCurrentDisplay();
        }
        else
        {
            // The run changes the state before it first waits, so its task is stored afterwards. A `with` around the
            // call would copy the state from before the run started and lose those changes.
            var allShown = ShowQueuedSnackbars();
            _state = _state with { AllShown = allShown };
        }

        await _state.AllShown.ConfigureAwait(true);
    }

    /// <summary>Hides the current snackbar early. The next one in the queue then follows.</summary>
    /// <returns>A task that finishes when the snackbar has left the screen. It finishes at once when none is shown.</returns>
    public virtual async Task HideCurrent()
    {
        // Disposal already ended the display, and the token source is gone.
        if (_state.IsDisposed || CurrentSnackbar is null)
        {
            return;
        }

        EndCurrentDisplay();
        await _state.CurrentHidden.ConfigureAwait(true);
    }

    /// <summary>Hides the current snackbar at once when the presenter leaves the screen.</summary>
    protected virtual void OnUnloaded()
    {
        if (_state.IsDisposed || CurrentSnackbar is not { } snackbar)
        {
            return;
        }

        SetShown(snackbar, false);
        CurrentSnackbar = null;
        EndCurrentDisplay();
    }

    /// <summary>Releases resources owned by the presenter.</summary>
    /// <param name="disposing">Whether the call originates from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || _state.IsDisposed)
        {
            return;
        }

        _state = _state with { IsDisposed = true };
        CancellationTokenSource.Cancel();
        CancellationTokenSource.Dispose();
    }

    /// <summary>Resets the cancellation token source.</summary>
    protected void ResetCancellationTokenSource()
    {
        CancellationTokenSource.Dispose();
        CancellationTokenSource = new();
    }

    /// <summary>Ends the display time of the current snackbar, and gets ready for the next one.</summary>
    private void EndCurrentDisplay()
    {
        // Disposing cancels the display itself, and the token source cannot be used afterwards.
        if (_state.IsDisposed)
        {
            return;
        }

        CancellationTokenSource.Cancel();
        ResetCancellationTokenSource();
    }

    /// <summary>Shows waiting snackbars one after another until none are left.</summary>
    /// <returns>A task that finishes when there is nothing left to show.</returns>
    private async Task ShowQueuedSnackbars()
    {
        _state = _state with { IsShowing = true };
        try
        {
            while (!_state.IsDisposed && TakeNext() is { } snackbar)
            {
                var hidden = ShowSnackbar(snackbar);
                _state = _state with { CurrentHidden = hidden };
                await hidden.ConfigureAwait(true);
            }
        }
        finally
        {
            _state = _state with { IsShowing = false };
        }
    }

    /// <summary>Takes the snackbar to show next.</summary>
    /// <returns>The snackbar, or <see langword="null"/> when none are waiting.</returns>
    private Snackbar? TakeNext()
    {
        var snackbar = SnackbarQueue.TakeNext(_state.Next, Queue);
        _state = _state with { Next = null };
        return snackbar;
    }

    /// <summary>Shows a snackbar for its display time and hides it again.</summary>
    /// <param name="snackbar">The snackbar to show.</param>
    /// <returns>A task that finishes when the snackbar has left the screen.</returns>
    private async Task ShowSnackbar(Snackbar snackbar)
    {
        var endOfDisplay = CancellationTokenSource.Token;
        CurrentSnackbar = snackbar;
        SetShown(snackbar, true);
        await SnackbarQueue.HoldAsync(snackbar.Timeout, endOfDisplay).ConfigureAwait(true);
        SetShown(snackbar, false);

        // The display token may already be canceled, and the hide must still finish for the next snackbar to show.
        await Task.Delay(HideTransitionDurationMilliseconds, CancellationToken.None).ConfigureAwait(true);
        CurrentSnackbar = null;
    }
}
