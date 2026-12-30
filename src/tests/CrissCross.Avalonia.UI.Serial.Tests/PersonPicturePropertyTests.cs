// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="PersonPicture"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>DisplayName</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayName_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PersonPicture()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DisplayName = value;
                return EqualityComparer<string>.Default.Equals(
                    target.DisplayName,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PersonPicture.DisplayNameProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PersonPicture.DisplayNameProperty.Name).IsEqualTo(nameof(PersonPicture.DisplayName));
    }

    /// <summary>Checks <c>Initials</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initials_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PersonPicture()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Initials = value;
                return EqualityComparer<string>.Default.Equals(
                    target.Initials,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PersonPicture.InitialsProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PersonPicture.InitialsProperty.Name).IsEqualTo(nameof(PersonPicture.Initials));
    }

    /// <summary>Checks <c>IsGroup</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsGroup_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PersonPicture()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsGroup = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsGroup,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PersonPicture.IsGroupProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PersonPicture.IsGroupProperty.Name).IsEqualTo(nameof(PersonPicture.IsGroup));
    }

    /// <summary>Checks <c>BadgeNumber</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadgeNumber_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PersonPicture()),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.BadgeNumber = value;
                return EqualityComparer<int>.Default.Equals(
                    target.BadgeNumber,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PersonPicture.BadgeNumberProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PersonPicture.BadgeNumberProperty.Name).IsEqualTo(nameof(PersonPicture.BadgeNumber));
    }

    /// <summary>Checks <c>BadgeGlyph</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadgeGlyph_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PersonPicture()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.BadgeGlyph = value;
                return EqualityComparer<string>.Default.Equals(
                    target.BadgeGlyph,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PersonPicture.BadgeGlyphProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PersonPicture.BadgeGlyphProperty.Name).IsEqualTo(nameof(PersonPicture.BadgeGlyph));
    }

    /// <summary>Checks <c>BadgeText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadgeText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PersonPicture()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.BadgeText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.BadgeText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PersonPicture.BadgeTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PersonPicture.BadgeTextProperty.Name).IsEqualTo(nameof(PersonPicture.BadgeText));
    }
}
