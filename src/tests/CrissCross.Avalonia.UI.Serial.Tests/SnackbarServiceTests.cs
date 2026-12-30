// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the service shows its messages in the presenter it was given.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class SnackbarServiceTests
{
    /// <summary>The title of the messages.</summary>
    private const string Heading = "File";

    /// <summary>The text of the messages.</summary>
    private const string Message = "Saved";

    /// <summary>A display time that differs from the default.</summary>
    private static readonly TimeSpan Long = TimeSpan.FromMinutes(1);

    /// <summary>Checks each short form fills in what was left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShortForms_UseTheDefaults()
    {
        var icon = new IconElement();
        await CheckAsync(static service => service.Show(Heading, Message), ControlAppearance.Secondary, null, false);
        await CheckAsync(static service => service.Show(Heading, Message, ControlAppearance.Danger), ControlAppearance.Danger, null, false);
        await CheckAsync(service => service.Show(Heading, Message, icon), ControlAppearance.Secondary, icon, false);
        await CheckAsync(static service => service.Show(Heading, Message, Long), ControlAppearance.Secondary, null, true);
        await CheckAsync(static service => service.Show(Heading, Message, ControlAppearance.Danger, Long), ControlAppearance.Danger, null, true);
        await CheckAsync(static service => service.Show(Heading, Message, new IconElement(), Long), ControlAppearance.Secondary, null, true, true);
        await CheckAsync(
            static service => service.Show(Heading, Message, ControlAppearance.Danger, null, TimeSpan.Zero),
            ControlAppearance.Danger,
            null,
            false);
    }

    /// <summary>Checks a service without a presenter says so instead of showing a message.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithoutAPresenter_Throws()
    {
        var service = new SnackbarService();

        await Assert.That(service.GetSnackbarPresenter).Throws<InvalidOperationException>();
        await Assert.That(() => service.Show(Heading, Message, ControlAppearance.Primary, null, TimeSpan.Zero)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the service and the snackbar refuse a time that cannot be waited for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NegativeTimeout_IsRefused()
    {
        var negative = TimeSpan.FromSeconds(-1);
        using var presenter = new SnackbarPresenter();
        var snackbar = new Snackbar(presenter);
        var before = snackbar.Timeout;

        await Assert.That(() => new SnackbarService { DefaultTimeOut = negative }).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => snackbar.Timeout = negative).Throws<ArgumentOutOfRangeException>();
        await Assert.That(snackbar.Timeout).IsEqualTo(before);
    }

    /// <summary>Checks messages follow the service to another presenter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherPresenter_ShowsTheNextMessage()
    {
        using var first = new SnackbarPresenter();
        using var second = new SnackbarPresenter();
        var service = new SnackbarService();
        service.SetSnackbarPresenter(first);
        service.Show(Heading, Message, Long);
        await Assert.That(first.SnackbarContent).IsNotNull();

        service.SetSnackbarPresenter(second);
        service.Show(Heading, Message, Long);

        await Assert.That(service.GetSnackbarPresenter()).IsSameReferenceAs(second);
        await Assert.That(second.SnackbarContent).IsNotNull();
    }

    /// <summary>Checks the message that a call shows.</summary>
    /// <param name="show">Shows the message.</param>
    /// <param name="appearance">The expected look.</param>
    /// <param name="icon">The expected icon.</param>
    /// <param name="isLong">Whether it stays for the longer time.</param>
    /// <param name="hasOwnIcon">Whether any icon will do.</param>
    /// <returns>A task representing the check.</returns>
    private static async Task CheckAsync(Action<ISnackbarService> show, ControlAppearance appearance, IconElement? icon, bool isLong, bool hasOwnIcon = false)
    {
        using var presenter = new SnackbarPresenter();
        var service = new SnackbarService();
        service.SetSnackbarPresenter(presenter);
        show(service);
        var snackbar = presenter.SnackbarContent!;

        await Assert.That(snackbar.Title).IsEqualTo(Heading);
        await Assert.That(snackbar.Content).IsEqualTo(Message);
        await Assert.That(snackbar.Appearance).IsEqualTo(appearance);
        await Assert.That(snackbar.Timeout).IsEqualTo(isLong ? Long : service.DefaultTimeOut);
        await Assert.That(hasOwnIcon ? snackbar.Icon is not null : ReferenceEquals(snackbar.Icon, icon)).IsTrue();
    }
}
