// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using BreadcrumbBar = CrissCross.Reactive.WPF.UI.Controls.BreadcrumbBar;
#else
using BreadcrumbBar = CrissCross.WPF.UI.Controls.BreadcrumbBar;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Command field of <c>BreadcrumbBar</c>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>The template command field holds the command each bar reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommandProperty_HoldsTheCommand() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new BreadcrumbBar(),
            BreadcrumbBar.TemplateButtonCommandProperty,
            static o => o.TemplateButtonCommand)).IsTrue();
}
