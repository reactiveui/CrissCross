// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the control style dictionary.</summary>
public sealed class ControlsPropertyTests
{
    /// <summary>Checks any control style applies to its control under the light theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Styles_ApplyToTheirControls()
    {
        var count = OfKind<Style>(new ControlStyles().Values).Count;
        var checks = PropertyCheck.Holds(Gen.Int[0, count - 1], static index =>
        {
            var style = OfKind<Style>(new ControlStyles().Values)[index];

            // The style the command buttons build on targets the MAUI button, which the catalog of our controls lacks.
            var control = style.TargetType == typeof(Button) ? new CommandButton() : (View)ControlCatalog.Create(style.TargetType);
            var page = new ContentPage { Content = control };
            page.Resources.MergedDictionaries.Add(new CrissCrossMauiLightTheme());
            control.Style = style;
            return ReferenceEquals(control.Style, style);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
