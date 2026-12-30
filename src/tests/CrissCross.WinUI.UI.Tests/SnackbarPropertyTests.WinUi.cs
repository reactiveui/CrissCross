// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>The checks of <c>Snackbar</c> that need WinUI.</summary>
public sealed partial class SnackbarPropertyTests
{
    /// <summary>Verifies a new snackbar is hidden, lasts two seconds and can be closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_SetsTheDefaults()
    {
        var presenter = new SnackbarPresenter();
        var snackbar = new ExposedSnackbar(presenter);
        await Assert.That((ReferenceEquals(snackbar.ExposedPresenter, presenter)
                && snackbar.IsCloseButtonEnabled
                && !snackbar.IsShown
                && snackbar.Timeout == TimeSpan.FromSeconds(DefaultSeconds)
                && snackbar.Appearance == ControlAppearance.Secondary
                && snackbar.Title is null && snackbar.TitleTemplate is null && snackbar.Icon is null
                && snackbar.SlideTransform is not null
                && snackbar.TemplateButtonCommand is not null)).IsTrue();
    }
}
