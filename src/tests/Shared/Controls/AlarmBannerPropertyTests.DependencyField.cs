// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using AppBar = CrissCross.Reactive.WinUI.UI.AppBar;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using AppBar = CrissCross.WinUI.UI.AppBar;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>AlarmBanner</c>.</summary>
public sealed partial class AlarmBannerPropertyTests
{
    /// <summary>Verifies each read-only field reads the same as its property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadOnlyFields_AgreeWithTheirProperties()
    {
        await Assert.That(await UiProperty.Agrees(static () => new AlarmBanner(), AlarmBanner.AcknowledgeCommandProperty, static o => o.AcknowledgeCommand)).IsTrue();
        await Assert.That(await UiProperty.Agrees(static () => new AlarmBanner(), AlarmBanner.CloseCommandProperty, static o => o.CloseCommand)).IsTrue();
        await Assert.That(await UiProperty.Agrees(static () => new BreadcrumbBar(), BreadcrumbBar.TemplateButtonCommandProperty, static o => o.TemplateButtonCommand)).IsTrue();
        await Assert.That(await UiProperty.Agrees(static () => new InfoBar(), InfoBar.TemplateButtonCommandProperty, static o => o.TemplateButtonCommand)).IsTrue();
        await Assert.That(await UiProperty.Agrees(static () => new ThumbRate(), ThumbRate.TemplateButtonCommandProperty, static o => o.TemplateButtonCommand)).IsTrue();
        await Assert.That(await UiProperty.Agrees(static () => new TitleBar(), TitleBar.TemplateButtonCommandProperty, static o => o.TemplateButtonCommand)).IsTrue();
        await Assert.That(await UiProperty.Agrees(static () => new Card(), Card.HasHeaderProperty, static o => o.HasHeader)).IsTrue();
        await Assert.That(await UiProperty.Agrees(static () => new Card(), Card.HasFooterProperty, static o => o.HasFooter)).IsTrue();
        await Assert.That(await UiProperty.Agrees(static () => new NavigationUserControl(), NavigationUserControl.NavigationFrameProperty, static o => o.NavigationFrame)).IsTrue();
    }
}
