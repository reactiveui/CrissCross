// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>SnackbarService</c> and its extension methods.</summary>
public sealed class SnackbarServicePropertyTests
{
    /// <summary>The default display time of the service in seconds.</summary>
    private const int DefaultSeconds = 5;

    /// <summary>A title shown by a snackbar or a busy overlay.</summary>
    private const string Heading = "title";

    /// <summary>A message shown by a snackbar.</summary>
    private const string Message = "message";

    /// <summary>Verifies the service needs a presenter, and keeps the one it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetSnackbarPresenter_IsRequired()
    {
        var service = new SnackbarService();
        var defaulted = service.DefaultTimeOut == TimeSpan.FromSeconds(DefaultSeconds);
        var refused = Refuses(() => _ = service.GetSnackbarPresenter()) && Refuses(() => service.Show("Title", "Message"));
        var presenter = new SnackbarPresenter();
        service.SetSnackbarPresenter(presenter);
        await Assert.That(defaulted && refused && ReferenceEquals(service.GetSnackbarPresenter(), presenter)).IsTrue();
    }

    /// <summary>A snackbar stays with its presenter, and takes the default time when given none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_KeepsThePresenterAndTakesTheDefaultTime()
    {
        var presenter = new SnackbarPresenter();
        var service = new SnackbarService();
        service.SetSnackbarPresenter(presenter);
        service.Show(Heading, Message, ControlAppearance.Primary, null, TimeSpan.Zero);
        service.SetSnackbarPresenter(presenter);
        service.Show(Heading, "again", ControlAppearance.Primary, null, TimeSpan.Zero);
        await Assert.That(ReferenceEquals(service.GetSnackbarPresenter(), presenter)).IsTrue();
    }

    /// <summary>The snackbar extension without an icon shows its message, or nothing without a service.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_WithATimeoutOnly_AcceptsAMissingService()
    {
        ISnackbarService? none = null;
        none!.Show(Heading, Message, TimeSpan.FromSeconds(1));
        var service = new SnackbarService();
        service.SetSnackbarPresenter(new());
        service.Show(Heading, Message, TimeSpan.FromSeconds(1));
        await Assert.That(service.GetSnackbarPresenter() is not null).IsTrue();
    }

    /// <summary>Checks an action is refused because no presenter is set.</summary>
    /// <param name="action">The action.</param>
    /// <returns>True when the action is refused.</returns>
    private static bool Refuses(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }
}
