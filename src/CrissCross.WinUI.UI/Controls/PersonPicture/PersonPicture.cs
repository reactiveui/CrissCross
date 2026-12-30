// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a person or group as a profile image, initials or a default icon, with an optional badge.</summary>
/// <seealso cref="Control" />
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Photo")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Initials")]
[TemplateVisualState(GroupName = "CommonStates", Name = "NoPhotoOrInitials")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Group")]
[TemplateVisualState(GroupName = "BadgeStates", Name = "NoBadge")]
[TemplateVisualState(GroupName = "BadgeStates", Name = "BadgeWithoutImageSource")]
[TemplateVisualState(GroupName = "BadgeStates", Name = "BadgeWithImageSource")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class PersonPicture : Control, IDisposable
{
    /// <summary>Initializes a new instance of the <see cref="PersonPicture"/> class.</summary>
    public PersonPicture()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(PersonPicture));
        TemplateSettings = new();
        SizeChanged += OnSizeChanged;
    }

    /// <summary>Gets the square size required after a size change.</summary>
    /// <param name="oldWidth">The width before the change.</param>
    /// <param name="oldHeight">The height before the change.</param>
    /// <param name="newWidth">The width after the change.</param>
    /// <param name="newHeight">The height after the change.</param>
    /// <returns>The changed side, the shorter side when both changed, or <see langword="null"/> when neither did.</returns>
    internal static double? GetSquareSize(double oldWidth, double oldHeight, double newWidth, double newHeight)
    {
        var widthChanged = !DoubleComparison.AreClose(newWidth, oldWidth);
        var heightChanged = !DoubleComparison.AreClose(newHeight, oldHeight);

        if (widthChanged)
        {
            return heightChanged ? Math.Min(newWidth, newHeight) : newWidth;
        }

        return heightChanged ? newHeight : null;
    }

    /// <summary>Gets the font size for a part of the picture. A font size below 1 is not valid.</summary>
    /// <param name="size">The size of the part.</param>
    /// <param name="ratio">The share of the size that the text takes.</param>
    /// <returns>The font size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double GetFontSize(double size, double ratio) => Math.Max(1D, size * ratio);

    /// <summary>Makes the picture square after a change of size, and sizes the parts to it.</summary>
    /// <param name="previous">The size before the change.</param>
    /// <param name="current">The size after the change.</param>
    internal void Square(Size previous, Size current)
    {
        var squareSize = GetSquareSize(previous.Width, previous.Height, current.Width, current.Height);
        if (squareSize is null)
        {
            return;
        }

        Height = squareSize.Value;
        Width = squareSize.Value;

        UpdatePartSizes(squareSize.Value);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // The template declares the WinUI icon, which the FontIcon of this library does not match.
        _state = _state with
        {
            InitialsTextBlock = GetTemplateChild("InitialsTextBlock") as Microsoft.UI.Xaml.Controls.TextBlock,
            ContactIcon = GetTemplateChild("ContactIcon") as FrameworkElement,
            PeopleIcon = GetTemplateChild("PeopleIcon") as FrameworkElement,
            BadgeNumberTextBlock = GetTemplateChild("BadgeNumberTextBlock") as Microsoft.UI.Xaml.Controls.TextBlock,
            BadgeGlyphIcon = GetTemplateChild("BadgeGlyphIcon") as Microsoft.UI.Xaml.Controls.FontIcon,
            BadgingEllipse = GetTemplateChild("BadgingEllipse") as Ellipse,
            BadgingBackgroundEllipse = GetTemplateChild("BadgingBackgroundEllipse") as Ellipse,
        };

        UpdatePartSizes(Math.Min(ActualWidth, ActualHeight));
        UpdateBadge();
        UpdateIfReady();
    }

    /// <summary>Core dispose logic.</summary>
    /// <param name="disposing">True when called from Dispose.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        SizeChanged -= OnSizeChanged;
    }

    /// <summary>Makes an element square.</summary>
    /// <param name="element">The element, or <see langword="null"/> when the template does not have it.</param>
    /// <param name="size">The width and height.</param>
    private static void SetSquareSize(FrameworkElement? element, double size)
    {
        if (element is null)
        {
            return;
        }

        element.Width = size;
        element.Height = size;
    }

    /// <summary>Clears the number and the glyph of the badge.</summary>
    private void ClearBadgeText()
    {
        if (_state.BadgeNumberTextBlock is not null)
        {
            _state.BadgeNumberTextBlock.Text = string.Empty;
        }

        if (_state.BadgeGlyphIcon is null)
        {
            return;
        }

        _state.BadgeGlyphIcon.Glyph = string.Empty;
    }

    /// <summary>Updates the state of the Badging element.</summary>
    private void UpdateBadge()
    {
        if (BadgeImageSource is not null)
        {
            UpdateBadgeImageSource();
        }
        else if (BadgeNumber != 0)
        {
            UpdateBadgeNumber();
        }
        else if (!string.IsNullOrEmpty(BadgeGlyph))
        {
            UpdateBadgeGlyph();
        }
        else
        { // No badge properties set, so clear the badge XAML
            _ = VisualStateManager.GoToState(this, NoBadgeVisualState, false);
            ClearBadgeText();
        }

        UpdateAutomationName();
    }

    /// <summary>Updates Badging Number text element.</summary>
    private void UpdateBadgeNumber()
    {
        if (_state.BadgingEllipse is null || _state.BadgeNumberTextBlock is null)
        {
            return;
        }

        ClearBadgeText();
        var badgeNumber = BadgeNumber;

        if (badgeNumber <= 0)
        {
            _ = VisualStateManager.GoToState(this, NoBadgeVisualState, false);
            return;
        }

        // should have badging number to show if we are here
        _ = VisualStateManager.GoToState(this, "BadgeWithoutImageSource", false);

        _state.BadgeNumberTextBlock.Text = CrissCross.ControlRules.PersonText.Badge(badgeNumber, null);
    }

    /// <summary>Updates Badging Glyph element.</summary>
    private void UpdateBadgeGlyph()
    {
        if (_state.BadgingEllipse is null || _state.BadgeGlyphIcon is null)
        {
            return;
        }

        ClearBadgeText();

        // should have badging Glyph to show if we are here
        _ = VisualStateManager.GoToState(this, "BadgeWithoutImageSource", false);

        _state.BadgeGlyphIcon.Glyph = BadgeGlyph;
    }

    /// <summary>Shows the badge image.</summary>
    private void UpdateBadgeImageSource()
    {
        if (_state.BadgingEllipse is null)
        {
            return;
        }

        var brush = _state.BadgeImageBrush ?? new() { Stretch = Stretch.UniformToFill };
        _state = _state with { BadgeImageBrush = brush };
        brush.ImageSource = BadgeImageSource;
        _state.BadgingEllipse.Fill = brush;
        ClearBadgeText();
        _ = VisualStateManager.GoToState(this, "BadgeWithImageSource", false);
    }

    /// <summary>Keeps the picture square and adjusts the size of its initials and badge.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnSizeChanged(object sender, SizeChangedEventArgs args) => Square(args.PreviousSize, args.NewSize);

    /// <summary>Sizes the initials, the placeholder icons and the badge for the picture.</summary>
    /// <param name="size">The width and height of the picture.</param>
    private void UpdatePartSizes(double size)
    {
        var fontSize = GetFontSize(size, InitialsFontSizeRatio);
        if (_state.InitialsTextBlock is not null)
        {
            _state.InitialsTextBlock.FontSize = fontSize;
        }

        SetSquareSize(_state.ContactIcon, fontSize);
        SetSquareSize(_state.PeopleIcon, fontSize);

        var badgeSize = size * BadgeSizeRatio;
        SetSquareSize(_state.BadgingEllipse, badgeSize);
        SetSquareSize(_state.BadgingBackgroundEllipse, badgeSize);
        var badgeFontSize = GetFontSize(badgeSize, BadgeFontSizeRatio);
        if (_state.BadgeNumberTextBlock is not null)
        {
            _state.BadgeNumberTextBlock.FontSize = badgeFontSize;
        }

        if (_state.BadgeGlyphIcon is null)
        {
            return;
        }

        _state.BadgeGlyphIcon.FontSize = badgeFontSize;
    }
}
