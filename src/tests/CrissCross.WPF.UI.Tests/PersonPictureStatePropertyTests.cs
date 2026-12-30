// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using System.Windows.Shapes;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>PersonPictureState</c>.</summary>
public sealed class PersonPictureStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<PersonPictureState>[] Members =
    [
        StateChanges.Member(
            static (PersonPictureState state, System.Windows.Controls.TextBlock? value) => state with { InitialsTextBlock = value },
            static state => state.InitialsTextBlock,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.TextBlock>())),
        StateChanges.Member(
            static (PersonPictureState state, System.Windows.Controls.TextBlock? value) => state with { BadgeNumberTextBlock = value },
            static state => state.BadgeNumberTextBlock,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.TextBlock>())),
        StateChanges.Member(
            static (PersonPictureState state, FontIcon? value) => state with { BadgeGlyphIcon = value },
            static state => state.BadgeGlyphIcon,
            StateValues.OrNull(StateValues.Instances<FontIcon>())),
        StateChanges.Member(
            static (PersonPictureState state, ImageBrush? value) => state with { BadgeImageBrush = value },
            static state => state.BadgeImageBrush,
            StateValues.OrNull(StateValues.Instances<ImageBrush>())),
        StateChanges.Member(
            static (PersonPictureState state, Ellipse? value) => state with { BadgingEllipse = value },
            static state => state.BadgingEllipse,
            StateValues.OrNull(StateValues.Instances<Ellipse>())),
        StateChanges.Member(
            static (PersonPictureState state, Ellipse? value) => state with { BadgingBackgroundEllipse = value },
            static state => state.BadgingBackgroundEllipse,
            StateValues.OrNull(StateValues.Instances<Ellipse>())),
        StateChanges.Member(
            static (PersonPictureState state, string? value) => state with { DisplayNameInitials = value },
            static state => state.DisplayNameInitials,
            StateValues.OrNull([string.Empty, "one", "two"])),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(PersonPictureState), Members)).ThrowsNothing();
}
