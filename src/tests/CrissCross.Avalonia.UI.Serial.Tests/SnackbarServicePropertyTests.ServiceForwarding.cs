// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
#endif
using static CrissCross.Avalonia.UI.Tests.ServiceForwardingPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;
using CheckBox = Avalonia.Controls.CheckBox;
using Rect = Avalonia.Rect;
using StackPanel = Avalonia.Controls.StackPanel;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SnackbarService</c>.</summary>
public sealed partial class SnackbarServicePropertyTests
{
    /// <summary>Checks each snackbar overload passes on what it was given and a default for the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SnackbarOverloads_FillInTheDefaults()
    {
        Gen.Select(Gen.Int[0, Overloads - 1], Gen.String, Gen.String, Gen.Enum<ControlAppearance>(), Gen.Int[1, Longest], Drawn.Of).Sample(
            static (overload, title, message, appearance, seconds) =>
            {
                var service = new Recorder();
                var icon = new SymbolIcon();
                var timeout = TimeSpan.FromSeconds(seconds);
                var expected = Show(service, overload, title, message, appearance, icon, timeout);
                return service.Shown == expected;
            },
            threads: 1);

        await Assert.That(static () => new SnackbarService().GetSnackbarPresenter()).Throws<InvalidOperationException>();
    }

    /// <summary>Checks the snackbar service shows one snackbar holding what it was last given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SnackbarService_ShowsWhatItWasGiven()
    {
        Gen.Select(Gen.String, Gen.String, Gen.Enum<ControlAppearance>(), Gen.Int[0, Longest], Drawn.Of).Sample(
            static (title, message, appearance, seconds) =>
            {
                var presenter = new SnackbarPresenter();
                var service = new SnackbarService { DefaultTimeOut = TimeSpan.FromSeconds(Longest) };
                service.SetSnackbarPresenter(presenter);
                var icon = new SymbolIcon();
                service.Show(title, message, appearance, icon, TimeSpan.FromSeconds(seconds));
                var shown = presenter.Content as Snackbar;
                var isShown = shown is not null
                    && shown.Title is string heading && heading == title
                    && shown.Content is string content && content == message
                    && shown.Appearance == appearance
                    && ReferenceEquals(shown.Icon, icon)
                    && shown.Timeout == TimeSpan.FromSeconds(seconds == 0 ? Longest : seconds)
                    && ReferenceEquals(service.GetSnackbarPresenter(), presenter);
                presenter.Dispose();
                return isShown;
            },
            iter: ServiceForwardingPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(static () => new SnackbarService().Show(string.Empty, string.Empty, ControlAppearance.Primary, null, default)).Throws<ArgumentNullException>();
    }
}
