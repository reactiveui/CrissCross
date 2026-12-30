// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.PersonPictureTextFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PersonPicture</c>.</summary>
public sealed class PersonPictureTests
{
    /// <summary>The initials come from the display name until some are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Initials_ComeFromTheNameUntilSomeAreGiven()
    {
        var picture = new PersonPicture { DisplayName = "Ada Lovelace" };
        var window = Show(picture);
        var fromName = Text(picture, "InitialsText");
        picture.Initials = "XY";
        var given = Text(picture, "InitialsText");
        window.Close();

        await Assert.That(fromName).IsEqualTo("AL");
        await Assert.That(given).IsEqualTo("XY");
    }

    /// <summary>The badge shows only when there is a number or a glyph.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Badge_ShowsTheNumber()
    {
        var picture = new PersonPicture();
        var window = Show(picture);
        var badge = Part<global::Avalonia.Controls.Border>(picture, "BadgeBorder");
        var isShownEmpty = badge.IsVisible;
        picture.BadgeNumber = TooManyToWrite;
        var isShown = badge.IsVisible;
        var text = Text(picture, "BadgeText");
        window.Close();

        await Assert.That(isShownEmpty).IsFalse();
        await Assert.That(isShown).IsTrue();
        await Assert.That(text).IsEqualTo("99+");
    }
}
