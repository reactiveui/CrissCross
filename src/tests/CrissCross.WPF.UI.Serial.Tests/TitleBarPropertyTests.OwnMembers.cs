// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using TitleBar = CrissCross.Reactive.WPF.UI.Controls.TitleBar;
#else
using TitleBar = CrissCross.WPF.UI.Controls.TitleBar;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property fields of <c>TitleBar</c>.</summary>
public sealed partial class TitleBarPropertyTests
{
    /// <summary>The maximized and template command fields hold what the title bar reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyFields_HoldWhatTheBarReports()
    {
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.IsMaximizedProperty,
            Gen.Bool,
            static (owner, value) => owner.IsMaximized = value,
            static owner => owner.IsMaximized)).IsTrue();
        await Assert.That(await UiProperty.Agrees(
            static () => new TitleBar(),
            TitleBar.TemplateButtonCommandProperty,
            static o => o.TemplateButtonCommand)).IsTrue();
    }
}
