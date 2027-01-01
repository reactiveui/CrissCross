// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A templated control that represents a person or a group, with a name, initials and an optional badge.</summary>
/// <remarks>The control template decides how these values appear.</remarks>
[System.Diagnostics.DebuggerDisplay("PersonPicture: {DisplayName}")]
public class PersonPicture : TemplatedControl
{
    /// <summary>Property for <see cref="DisplayName"/>.</summary>
    public static readonly StyledProperty<string> DisplayNameProperty = AvaloniaProperty.Register<
        PersonPicture,
        string
    >(nameof(DisplayName), string.Empty);

    /// <summary>Property for <see cref="Initials"/>.</summary>
    public static readonly StyledProperty<string> InitialsProperty = AvaloniaProperty.Register<PersonPicture, string>(
        nameof(Initials),
        string.Empty);

    /// <summary>Property for <see cref="IsGroup"/>.</summary>
    public static readonly StyledProperty<bool> IsGroupProperty = AvaloniaProperty.Register<PersonPicture, bool>(
        nameof(IsGroup),
        false);

    /// <summary>Property for <see cref="BadgeNumber"/>.</summary>
    public static readonly StyledProperty<int> BadgeNumberProperty = AvaloniaProperty.Register<PersonPicture, int>(
        nameof(BadgeNumber),
        0);

    /// <summary>Property for <see cref="BadgeGlyph"/>.</summary>
    public static readonly StyledProperty<string> BadgeGlyphProperty = AvaloniaProperty.Register<PersonPicture, string>(
        nameof(BadgeGlyph),
        string.Empty);

    /// <summary>Property for <see cref="BadgeText"/>.</summary>
    public static readonly StyledProperty<string> BadgeTextProperty = AvaloniaProperty.Register<PersonPicture, string>(
        nameof(BadgeText),
        string.Empty);

    /// <summary>The values that change while the object is in use.</summary>
    private PersonPictureState _state;

    /// <summary>Gets or sets the name of the person or group. The default is an empty string.</summary>
    public string DisplayName
    {
        get => GetValue(DisplayNameProperty);
        set => SetValue(DisplayNameProperty, value);
    }

    /// <summary>Gets or sets the initials of the person. The default is an empty string, which shows the initials made from <see cref="DisplayName"/>.</summary>
    public string Initials
    {
        get => GetValue(InitialsProperty);
        set => SetValue(InitialsProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the picture represents a group. The default is <see langword="false"/>.</summary>
    public bool IsGroup
    {
        get => GetValue(IsGroupProperty);
        set => SetValue(IsGroupProperty, value);
    }

    /// <summary>Gets or sets the number for the badge. The default is 0.</summary>
    public int BadgeNumber
    {
        get => GetValue(BadgeNumberProperty);
        set => SetValue(BadgeNumberProperty, value);
    }

    /// <summary>Gets or sets the glyph (icon character) for the badge. The default is an empty string.</summary>
    public string BadgeGlyph
    {
        get => GetValue(BadgeGlyphProperty);
        set => SetValue(BadgeGlyphProperty, value);
    }

    /// <summary>Gets or sets the text for the badge. The default is an empty string.</summary>
    public string BadgeText
    {
        get => GetValue(BadgeTextProperty);
        set => SetValue(BadgeTextProperty, value);
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnApplyTemplate(e);
        var nextInitialsPart = e.NameScope.Find<global::Avalonia.Controls.TextBlock>("InitialsText");
        _state = _state with { InitialsPart = nextInitialsPart };
        var nextBadgePart = e.NameScope.Find<global::Avalonia.Controls.Border>("BadgeBorder");
        _state = _state with { BadgePart = nextBadgePart };
        var nextBadgeTextPart = e.NameScope.Find<global::Avalonia.Controls.TextBlock>(nameof(BadgeText));
        _state = _state with { BadgeTextPart = nextBadgeTextPart };
        UpdateInitials();
        UpdateBadge();
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);
        base.OnPropertyChanged(change);
        if (change.Property == DisplayNameProperty || change.Property == InitialsProperty)
        {
            UpdateInitials();
        }
        else if (change.Property == BadgeNumberProperty || change.Property == BadgeGlyphProperty)
        {
            UpdateBadge();
        }
    }

    /// <summary>Shows the initials given, or else the ones made from the name.</summary>
    private void UpdateInitials()
    {
        if (_state.InitialsPart is null)
        {
            return;
        }

        // Initials are only worked out of the name when none were given.
        var given = Initials;
        _state.InitialsPart.Text = PersonText.Initials(
            given,
            string.IsNullOrWhiteSpace(given) ? InitialsGeneratorExtensions.InitialsFromDisplayName(DisplayName) : null);
    }

    /// <summary>Shows the badge number or glyph, or hides the badge.</summary>
    private void UpdateBadge()
    {
        if (_state.BadgePart is null || _state.BadgeTextPart is null)
        {
            return;
        }

        var text = PersonText.Badge(BadgeNumber, BadgeGlyph);
        _state.BadgeTextPart.Text = text;
        _state.BadgePart.IsVisible = text.Length > 0;
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct PersonPictureState
    {
        /// <summary>Gets the template text that shows the initials.</summary>
        public global::Avalonia.Controls.TextBlock? InitialsPart { get; init; }

        /// <summary>Gets the template badge.</summary>
        public global::Avalonia.Controls.Border? BadgePart { get; init; }

        /// <summary>Gets the template text of the badge.</summary>
        public global::Avalonia.Controls.TextBlock? BadgeTextPart { get; init; }
    }
}
