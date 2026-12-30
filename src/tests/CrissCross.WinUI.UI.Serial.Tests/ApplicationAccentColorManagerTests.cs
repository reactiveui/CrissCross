// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;

#if REACTIVE_SHIM
using ApplicationAccentColorManager = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationAccentColorManager;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ApplicationAccentColorManager = CrissCross.WinUI.UI.Appearance.ApplicationAccentColorManager;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the accent colors when the application gives their keys something else.</summary>
public sealed class ApplicationAccentColorManagerTests
{
    /// <summary>A resource that is not a color reads as transparent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Accents_ThatAreNotColors_AreTransparent()
    {
        const string text = "not a color";
        using var system = new ApplicationResourceOverride("SystemAccentColor", text);
        using var primary = new ApplicationResourceOverride("SystemAccentColorPrimary", text);
        using var secondary = new ApplicationResourceOverride("SystemAccentColorSecondary", text);
        using var tertiary = new ApplicationResourceOverride("SystemAccentColorTertiary", text);

        await Assert.That(ApplicationAccentColorManager.SystemAccent).IsEqualTo(Colors.Transparent);
        await Assert.That(ApplicationAccentColorManager.PrimaryAccent).IsEqualTo(Colors.Transparent);
        await Assert.That(ApplicationAccentColorManager.SecondaryAccent).IsEqualTo(Colors.Transparent);
        await Assert.That(ApplicationAccentColorManager.TertiaryAccent).IsEqualTo(Colors.Transparent);
    }
}
