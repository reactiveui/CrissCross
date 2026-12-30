// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>A service that provides methods related to displaying the <see cref="Snackbar"/>.</summary>
[System.Diagnostics.DebuggerDisplay("SnackbarService: {DefaultTimeOut}")]
public class SnackbarService : ISnackbarService
{
    /// <summary>The initial default timeout, in seconds.</summary>
    private const int DefaultTimeoutSeconds = 5;

    /// <summary>The presenter and the snackbar made for it.</summary>
    private SnackbarServiceState _state;

    /// <inheritdoc />
    public TimeSpan DefaultTimeOut { get; set => field = SnackbarTimeout.Check(value); } = TimeSpan.FromSeconds(DefaultTimeoutSeconds);

    /// <inheritdoc />
    public void SetSnackbarPresenter(SnackbarPresenter contentPresenter)
    {
        // A snackbar stays with the presenter it was created for.
        _state = new(contentPresenter, ReferenceEquals(_state.Presenter, contentPresenter) ? _state.Snackbar : null);
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No snackbar presenter has been set.</exception>
    public SnackbarPresenter GetSnackbarPresenter() =>
        _state.Presenter ?? throw new InvalidOperationException("The SnackbarPresenter has not been set.");

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">No snackbar presenter has been set.</exception>
    /// <remarks>
    /// The service reuses one snackbar and shows it at once, ahead of any queue. A zero <paramref name="timeout"/> uses <see cref="DefaultTimeOut"/>.
    /// </remarks>
    public void Show(
        string title,
        string message,
        ControlAppearance appearance,
        IIconElement? icon,
        TimeSpan timeout)
    {
        if (_state.Presenter is not { } presenter)
        {
            throw new ArgumentNullException("The SnackbarPresenter didn't set previously.");
        }

        if (_state.Snackbar is not { } snackbar)
        {
            snackbar = new(presenter);
            _state = _state with { Snackbar = snackbar };
        }

        snackbar.Title = title;
        snackbar.Content = message;
        snackbar.Appearance = appearance;
        snackbar.Icon = icon;
        snackbar.Timeout = timeout.TotalSeconds == 0 ? DefaultTimeOut : timeout;

        snackbar.Show(true);
    }
}
