// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml.Linq;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>BadgeAppearance</c>.</summary>
public sealed class BadgeAppearancePropertyTests
{
    /// <summary>Each property takes the key of its own part.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetKey_TakesTheKeyOfTheProperty() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            Gen.Enum<ControlAppearance>(),
            static (_, appearance) =>
                string.Equals(BadgeAppearance.GetKey(appearance, Badge.BackgroundProperty), BadgeAppearance.GetBackgroundKey(appearance), StringComparison.Ordinal)
                && string.Equals(BadgeAppearance.GetKey(appearance, Badge.ForegroundProperty), BadgeAppearance.GetForegroundKey(appearance), StringComparison.Ordinal)
                && (BadgeAppearance.GetForegroundKey(appearance) is not null) == appearance is ControlAppearance.Dark or ControlAppearance.Light)).IsTrue();
}
