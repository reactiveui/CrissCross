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

/// <summary>Tests for <c>ImageIcon</c>.</summary>
public sealed partial class ImageIconPropertyTests
{
    /// <summary>Checks path and image icons take the size of their content and draw only with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PathAndImageIcons_ShowTheirContent()
    {
        Gen.Select(Gen.Bool, Gen.Int[Smallest, Largest], Gen.Int[Smallest, Largest], Drawn.Of).Sample(
            static (hasContent, width, height) =>
            {
                using var source = new RenderTargetBitmap(new(width, height));
                using (var context = source.CreateDrawingContext())
                {
                    context.FillRectangle(Brushes.Blue, new(0, 0, width, height));
                }

                var path = new ExposedPathIcon { Data = hasContent ? new RectangleGeometry(new(0, 0, width, height)) : null, Foreground = Brushes.Red };
                var image = new ExposedImageIcon { Source = hasContent ? source : null };
                var expected = hasContent ? new Size(width, height) : default;
                var pathRoom = path.Room();
                var imageRoom = image.Room();
                return Every.One(
                    pathRoom == expected && imageRoom == expected,
                    Draws(path, pathRoom) == hasContent,
                    Draws(image, imageRoom) == hasContent,
                    path.Renders == 1 && path.Measures == 1,
                    image.Renders == 1 && image.Measures == 1);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new ExposedPathIcon().Render(null!)).Throws<ArgumentNullException>();
    }
}
