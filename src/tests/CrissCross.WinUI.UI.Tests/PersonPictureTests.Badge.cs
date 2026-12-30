// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using NativeFontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
#if REACTIVE_SHIM
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the badge of a shown <see cref="PersonPicture"/>.</summary>
public sealed partial class PersonPictureTests
{
    /// <summary>The largest number the badge writes out.</summary>
    private const int LargestShown = 99;

    /// <summary>The badge shows a number, then a glyph, then an image, in that order of preference.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Badge_ShowsTheNumberGlyphOrImage()
    {
        var picture = new PersonPicture();
        List<string> numbers = [];
        List<string> glyphs = [];
        var filled = false;
        await TestWindow.Show(picture, () =>
        {
            var number = TestWindow.Find<NativeTextBlock>(picture, "BadgeNumberTextBlock")!;
            var glyph = TestWindow.Find<NativeFontIcon>(picture, "BadgeGlyphIcon")!;
            var ellipse = TestWindow.Find<Ellipse>(picture, "BadgingEllipse")!;
            foreach (var value in (int[])[0, LargestShown, LargestShown + 1, -1])
            {
                picture.BadgeNumber = value;
                numbers.Add(number.Text);
            }

            picture.BadgeNumber = 0;
            foreach (var value in (string[])["x", string.Empty, "y"])
            {
                picture.BadgeGlyph = value;
                glyphs.Add(glyph.Glyph);
            }

            picture.BadgeImageSource = new BitmapImage();
            filled = ellipse.Fill is not null && glyph.Glyph.Length == 0;
            picture.BadgeImageSource = new BitmapImage();
            picture.Width = LargestShown;
            picture.Height = LargestShown;
            picture.UpdateLayout();
        });

        await Assert.That(numbers[1]).IsEqualTo("99");
        await Assert.That(numbers[2]).IsEqualTo("99+");
        await Assert.That(string.Join('|', glyphs)).IsEqualTo("x||y");
        await Assert.That(filled).IsTrue();
    }
}
