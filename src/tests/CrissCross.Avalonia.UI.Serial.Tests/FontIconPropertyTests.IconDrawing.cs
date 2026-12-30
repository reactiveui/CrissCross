// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using FontIcon = CrissCross.Reactive.Avalonia.UI.Controls.FontIcon;
using IconElement = CrissCross.Reactive.Avalonia.UI.Controls.IconElement;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using FontIcon = CrissCross.Avalonia.UI.Controls.FontIcon;
using IconElement = CrissCross.Avalonia.UI.Controls.IconElement;
#endif
using static CrissCross.Avalonia.UI.Tests.IconDrawingPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Control = Avalonia.Controls.Control;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FontIcon</c>.</summary>
public sealed partial class FontIconPropertyTests
{
    /// <summary>Checks a font icon measures at least its size and draws only with a glyph.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FontIcons_ShowTheirGlyph()
    {
        Gen.Select(Gen.OneOf(Gen.Const(default(string)), Gen.Const(string.Empty), Gen.Const("A"), Gen.Const("WW")), Gen.Int[Smallest, IconDrawingPropertyFixtures.Largest], Drawn.Of).Sample(
            static (glyph, size) =>
            {
                var icon = new ExposedFontIcon { Glyph = glyph, FontSize = size, Foreground = Brushes.Red };
                var measured = icon.Room();
                var isShown = !string.IsNullOrEmpty(glyph);
                return Every.One(
                    isShown ? measured.Width >= size && measured.Height >= size : measured == default,
                    Draws(icon, measured) == isShown,
                    icon.Measures == 1 && icon.Renders == 1);
            },
            iter: IconDrawingPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new FontIcon().Glyph).IsNullOrEmpty();
    }
}
