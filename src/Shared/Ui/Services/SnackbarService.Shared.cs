// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows brief messages in a configured <c>SnackbarPresenter</c>.</summary>
[System.Diagnostics.DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class SnackbarService : ISnackbarService
{
    /// <summary>Provides the default snackbar timeout in seconds.</summary>
    private const double DefaultTimeoutSeconds = 5D;

    /// <summary>The values that change.</summary>
    private SnackbarServiceState _state;

    /// <inheritdoc />
    public TimeSpan DefaultTimeOut
    {
        get;
        set => field = SnackbarTimeout.Check(value);
    } = TimeSpan.FromSeconds(DefaultTimeoutSeconds);

    /// <inheritdoc />
    public void SetSnackbarPresenter(SnackbarPresenter contentPresenter)
    {
        // A snackbar stays with the presenter it was created for.
        var snackbar = ReferenceEquals(_state.Presenter, contentPresenter) ? _state.Snackbar : null;
        _state = new(contentPresenter, snackbar);
    }

    /// <inheritdoc />
    public SnackbarPresenter GetSnackbarPresenter() =>
        _state.Presenter ?? throw new InvalidOperationException("The SnackbarPresenter was not set previously.");

    /// <inheritdoc />
    public void Show(string title, string message, ControlAppearance appearance, UiIcon? icon, TimeSpan timeout)
    {
        var presenter = GetSnackbarPresenter();
        var shownFor = timeout == TimeSpan.Zero ? DefaultTimeOut : SnackbarTimeout.Check(timeout);
        var snackbar = _state.Snackbar ?? new Snackbar(presenter);
        _state = _state with { Snackbar = snackbar };

        Fill(snackbar, new(title, message, appearance, icon, shownFor));
        snackbar.Show(true);
    }
}
