// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the person picture shows a picture or whole initials.</summary>
public sealed class PersonPicturePropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var sources = OrNull(Word.Select(static word => (ImageSource)new FileImageSource { File = word }));
        var checks = BindablePropertyCheck.Holds(Text, PersonPicture.DisplayNameProperty, static (PersonPicture c) => c.DisplayName, static (c, v) => c.DisplayName = v)
            + BindablePropertyCheck.Holds(Text, PersonPicture.InitialsProperty, static (PersonPicture c) => c.Initials, static (c, v) => c.Initials = v)
            + BindablePropertyCheck.Holds(sources, PersonPicture.SourceProperty, static (PersonPicture c) => c.Source, static (c, v) => c.Source = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a picture without initials shows those of the name, by the rule the other platforms use.</summary>
    /// <param name="name">The display name.</param>
    /// <param name="expected">The initials.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, "")]
    [Arguments("ada", "A")]
    [Arguments("ada\tking lovelace", "AL")]
    [Arguments("ada lovelace (maths)", "AL")]
    [Arguments("\u03A9 mega", "")] // Greek capital omega: no initials, as on the other platforms
    public async Task DisplayName_GivesTheInitials(string? name, string expected)
    {
        var picture = new PersonPicture { DisplayName = name };

        await Assert.That(LabelTexts(picture)).Contains(expected);
    }

    /// <summary>Checks explicit initials win, and a picture replaces the initials.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Properties_AreShown()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Text, Gen.Bool, Drawn.Of), static input =>
        {
            var (name, initials, hasImage) = input;
            ImageSource? source = hasImage ? new FileImageSource { File = "a.png" } : null;
            var picture = new PersonPicture { DisplayName = name, Initials = initials, Source = source };
            var label = Find<Label>(picture)[0];
            var expected = string.IsNullOrWhiteSpace(initials) ? (name ?? string.Empty).InitialsFromDisplayName() : initials;
            return picture.DisplayName == name
                && picture.Initials == initials
                && ReferenceEquals(picture.Source, source)
                && label.Text == expected
                && label.IsVisible != hasImage
                && Find<Image>(picture)[0].IsVisible == hasImage
                && SemanticProperties.GetDescription(picture) == (string.IsNullOrEmpty(name) ? expected : name);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
