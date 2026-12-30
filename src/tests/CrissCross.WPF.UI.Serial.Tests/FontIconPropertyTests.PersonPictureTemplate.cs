// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using TextBlock = System.Windows.Controls.TextBlock;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using TextBlock = System.Windows.Controls.TextBlock;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>FontIcon</c>.</summary>
public sealed partial class FontIconPropertyTests
{
    /// <summary>The name of the template part that shows the badge number.</summary>
    private const string BadgeNumberName = "BadgeNumberTextBlock";

    /// <summary>Verifies a glyph and an image badge are shown, and the badge text joins the name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadgeGlyphAndImage_AreShownAndNamed() =>
        await Assert.That(InAWindow(static picture =>
        {
            const string Words = "unread";
            const string Glyph = "\uE8BD";
            var icon = (FontIcon)picture.Template.FindName("BadgeGlyphIcon", picture);
            var number = (TextBlock)picture.Template.FindName(BadgeNumberName, picture);
            picture.Initials = "AL";

            picture.BadgeGlyph = Glyph;
            var glyphShown = icon.Glyph == Glyph && AutomationProperties.GetName(picture).Contains("AL", StringComparison.Ordinal);
            picture.BadgeText = Words;
            var glyphNamed = AutomationProperties.GetName(picture).Contains(Words, StringComparison.Ordinal);
            picture.BadgeNumber = 1;
            var numberNamed = number.Text == "1" && AutomationProperties.GetName(picture).Contains(Words, StringComparison.Ordinal);
            picture.BadgeNumber = 0;
            picture.BadgeGlyph = string.Empty;
            var cleared = string.IsNullOrEmpty(icon.Glyph) && number.Text.Length == 0;

            var image = Picture();
            picture.BadgeImageSource = image;
            var imageNamed = AutomationProperties.GetName(picture).Contains(Words, StringComparison.Ordinal);
            picture.BadgeText = string.Empty;
            var imageUnnamed = !AutomationProperties.GetName(picture).Contains(Words, StringComparison.Ordinal);
            picture.BadgeImageSource = null!;

            return glyphShown && glyphNamed && numberNamed && cleared && imageNamed && imageUnnamed
                && AutomationProperties.GetName(picture) == "AL";
        })).IsTrue();

    /// <summary>Makes a one pixel image.</summary>
    /// <returns>The image.</returns>
    private static BitmapSource Picture()
    {
        const int Dpi = 96;
        return BitmapSource.Create(1, 1, Dpi, Dpi, PixelFormats.Gray8, null, new byte[1], 1);
    }

    /// <summary>Shows a picture in a window and runs a check on it.</summary>
    /// <param name="check">The check.</param>
    /// <returns>The result of the check.</returns>
    private static bool InAWindow(Func<PersonPicture, bool> check)
    {
        using var picture = new PersonPicture();
        var window = new Window { Content = picture };
        window.Show();
        try
        {
            window.UpdateLayout();
            return check(picture);
        }
        finally
        {
            window.Close();
        }
    }
}
