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

/// <summary>Checks the rules of <c>ButtonAppearance</c>.</summary>
public sealed class ButtonAppearancePropertyTests
{
    /// <summary>The primary appearance names an accent resource for every part, and a property that is no part has none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetKey_NamesAResourceOfTheAppearance() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            Gen.Enum<ControlAppearance>(),
            static (_, appearance) =>
                ButtonAppearance.GetKey(appearance, UIElement.OpacityProperty) is null
                && ButtonAppearance.GetKey(ControlAppearance.Primary, Control.BackgroundProperty)!.StartsWith("Accent", StringComparison.Ordinal)
                && (ButtonAppearance.GetKey(appearance, Control.BackgroundProperty) is null) == appearance is ControlAppearance.Secondary)).IsTrue();
}
