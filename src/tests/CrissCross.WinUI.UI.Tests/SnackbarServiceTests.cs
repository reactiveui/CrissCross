// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>SnackbarService</c>.</summary>
public sealed class SnackbarServiceTests
{
    /// <summary>The snackbar service needs a presenter, and uses one snackbar for it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SnackbarService_ShowsOneSnackbarForItsPresenter()
    {
        const string title = "Title";
        var seen = string.Empty;
        using var presenter = new SnackbarPresenter();
        await TestWindow.Show(presenter, async () =>
        {
            var service = new SnackbarService();
            var refused = false;
            try
            {
                service.Show(title, "a", ControlAppearance.Primary, null, TimeSpan.Zero);
            }
            catch (InvalidOperationException)
            {
                refused = true;
            }

            service.DefaultTimeOut = TimeSpan.FromMinutes(1);
            service.SetSnackbarPresenter(presenter);
            service.Show(title, "b", ControlAppearance.Primary, null, TimeSpan.Zero);
            _ = await TestWindow.WaitUntil(() => presenter.Content is Snackbar);
            var first = presenter.Content;
            service.Show(title, "c", ControlAppearance.Secondary, null, TimeSpan.FromMinutes(1));
            _ = await TestWindow.WaitUntil(() => presenter.Content is Snackbar { Content: "c" });
            seen = $"{refused} {ReferenceEquals(first, presenter.Content)} {ReferenceEquals(service.GetSnackbarPresenter(), presenter)} {service.DefaultTimeOut.TotalMinutes}";
            await presenter.HideCurrent();
        });

        await Assert.That(seen).IsEqualTo("True True True 1");
    }
}
