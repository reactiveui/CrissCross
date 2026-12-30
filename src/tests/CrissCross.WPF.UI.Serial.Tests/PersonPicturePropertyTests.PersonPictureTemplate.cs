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

/// <summary>Checks <c>PersonPicture</c>.</summary>
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>The name of the template part that shows the badge number.</summary>
    private const string BadgeNumberName = "BadgeNumberTextBlock";

    /// <summary>The largest badge number that is written out.</summary>
    private const int LargestShown = 99;

    /// <summary>Verifies the badge shows the number up to the limit, and the name says how many there are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task BadgeNumber_IsShownUpToTheLimit() =>
        await Assert.That(InAWindow(static picture =>
        {
            const int Past = 30;
            const string Person = "Ada Lovelace";
            picture.DisplayName = Person;
            var shown = (TextBlock)picture.Template.FindName(BadgeNumberName, picture);
            for (var number = -1; number <= LargestShown + Past; number++)
            {
                picture.BadgeNumber = number;
                var expected = number <= 0 ? string.Empty : number.ToString(CultureInfo.CurrentCulture);
                expected = number > LargestShown ? "99+" : expected;
                var name = AutomationProperties.GetName(picture);
                var counted = number <= 0
                    ? name == Person
                    : name.Contains(Person, StringComparison.Ordinal) && name.Contains(number.ToString(CultureInfo.CurrentCulture), StringComparison.Ordinal);
                if (shown.Text != expected || !counted)
                {
                    return false;
                }
            }

            return true;
        })).IsTrue();

    /// <summary>Verifies the name, initials and image follow the person, whatever order they are set in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThePersonShown_FollowsTheProperties() =>
        await Assert.That(InAWindow(static picture =>
        {
            const string Person = "Grace Hopper";
            var unnamed = AutomationProperties.GetName(picture);
            picture.DisplayName = Person;
            var derived = picture.TemplateSettings.ActualInitials == "GH" && AutomationProperties.GetName(picture) == Person;
            picture.Initials = "XY";
            var chosen = picture.TemplateSettings.ActualInitials == "XY";

            picture.ProfilePicture = Picture();
            var brush = picture.TemplateSettings.ActualImageBrush;
            var second = Picture();
            picture.ProfilePicture = second;
            var reused = brush is not null && ReferenceEquals(brush, picture.TemplateSettings.ActualImageBrush) && ReferenceEquals(brush.ImageSource, second);
            picture.ProfilePicture = null!;
            var dropped = picture.TemplateSettings.ActualImageBrush is null;

            picture.IsGroup = true;
            var group = AutomationProperties.GetName(picture);
            picture.IsGroup = false;

            return unnamed.Length > 0 && derived && chosen && reused && dropped && group != Person && group.Length > 0
                && AutomationProperties.GetName(picture) == Person;
        })).IsTrue();

    /// <summary>Verifies a picture stays square and sizes its initials and badge to match.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Size_StaysSquareAndScalesTheTextAndBadge() =>
        await Assert.That(InAWindow(static picture =>
        {
            const double Small = 40;
            const double Large = 80;
            const double InitialsRatio = 0.42;
            const double BadgeRatio = 0.5;
            const double Close = 0.001;
            var initials = (TextBlock)picture.Template.FindName("InitialsTextBlock", picture);
            var badge = (Ellipse)picture.Template.FindName("BadgingEllipse", picture);

            bool Follows(double side) =>
                Math.Abs(picture.Width - side) < Close && Math.Abs(picture.Height - side) < Close
                && Math.Abs(initials.FontSize - (side * InitialsRatio)) < Close
                && Math.Abs(badge.Width - (side * BadgeRatio)) < Close;

            void Resize(Action change)
            {
                change();
                picture.UpdateLayout();
            }

            Resize(() =>
            {
                picture.Width = Large;
                picture.Height = Small;
            });
            var smallerSide = Follows(Small);
            Resize(() => picture.Width = Large);
            var widthAlone = Follows(Large);
            Resize(() => picture.Height = Small);
            return smallerSide && widthAlone && Follows(Small);
        })).IsTrue();

    /// <summary>Verifies a template without the named parts is left alone by every change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ATemplateWithoutParts_TakesEveryChange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const double Side = 40;
            var picture = new PersonPicture { Template = new(typeof(PersonPicture)) { VisualTree = new(typeof(System.Windows.Controls.Border)) } };
            var window = new Window { Content = picture };
            window.Show();
            try
            {
                picture.BadgeNumber = 1;
                picture.BadgeNumber = 0;
                picture.BadgeGlyph = "x";
                picture.BadgeGlyph = string.Empty;
                picture.BadgeImageSource = Picture();
                picture.Width = Side;
                picture.Height = Side;
                picture.UpdateLayout();
                return AutomationProperties.GetName(picture).Length > 0;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies each size change gives the square that fits it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareSize_TakesTheDimensionThatChanged()
    {
        const int Sides = 4;
        Gen.Select(Gen.Int[0, Sides], Gen.Int[0, Sides], Gen.Int[0, Sides], Gen.Int[0, Sides], Drawn.Of).Sample(static (width, height, nextWidth, nextHeight) =>
        {
            double? expected = Drawn.Of(width != nextWidth, height != nextHeight) switch
            {
                (true, true) => Math.Min(nextWidth, nextHeight),
                (true, false) => nextWidth,
                (false, true) => nextHeight,
                _ => null,
            };
            return Nullable.Equals(PersonPicture.SquareSize(new(width, height), new(nextWidth, nextHeight)), expected);
        });

        await Task.CompletedTask;
    }

    /// <summary>A template with plain WPF text blocks shows the badge number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_WritesTheBadgeNumberToAPlainTextBlock()
    {
        const int Number = 5;
        var root = new FrameworkElementFactory(typeof(System.Windows.Controls.Grid));
        root.AppendChild(new(typeof(System.Windows.Controls.TextBlock), BadgeNumberName));
        root.AppendChild(new(typeof(Ellipse), "BadgingEllipse"));
        var picture = new PersonPicture { Template = new(typeof(PersonPicture)) { VisualTree = root } };
        _ = picture.ApplyTemplate();
        picture.BadgeNumber = Number;
        var shown = (System.Windows.Controls.TextBlock)picture.Template.FindName(BadgeNumberName, picture);
        await Assert.That(shown.Text == "5").IsTrue();
    }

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
