// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;
using ToggleSwitch = CrissCross.Reactive.WinUI.UI.Controls.ToggleSwitch;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;
using ToggleSwitch = CrissCross.WinUI.UI.Controls.ToggleSwitch;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a shown <c>ToggleSwitch</c> says when it is switched.</summary>
public sealed partial class ToggleSwitchPropertyTests
{
    /// <summary>Switching shows the content of the new state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsChecked_Changed_ShowsTheContentOfTheState()
    {
        var toggle = new ToggleSwitch { OnContent = "Yes", OffContent = "No" };
        var seen = string.Empty;

        await TestWindow.Show(toggle, () =>
        {
            var presenter = TestWindow.Find<ContentPresenter>(toggle, nameof(ContentPresenter))!;
            var first = presenter.Content;
            toggle.IsChecked = true;
            var on = presenter.Content;
            toggle.IsChecked = false;
            seen = $"{first} {on} {presenter.Content}";
        });

        await Assert.That(seen).IsEqualTo("No Yes No");
    }
}
