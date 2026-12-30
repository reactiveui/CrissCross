// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Shapes;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a person or group as a profile image, initials or a default icon, with an optional badge.</summary>
/// <seealso cref="Control" />
[DebuggerDisplay("{ToString(),nq}")]
public partial class PersonPicture : Control, IDisposable
{
    /// <summary>Initializes a new instance of the <see cref="PersonPicture"/> class.</summary>
    public PersonPicture()
    {
        TemplateSettings = new();

        Unloaded += OnUnloaded;
        SizeChanged += OnSizeChanged;
    }

    /// <summary>When template applied.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        var initialsTextBlock = GetTemplateChild("InitialsTextBlock") as System.Windows.Controls.TextBlock;
        var badgeNumberTextBlock = GetTemplateChild("BadgeNumberTextBlock") as System.Windows.Controls.TextBlock;
        var badgeGlyphIcon = GetTemplateChild("BadgeGlyphIcon") as FontIcon;
        var badgingEllipse = GetTemplateChild("BadgingEllipse") as Ellipse;
        var badgingBackgroundEllipse = GetTemplateChild("BadgingBackgroundEllipse") as Ellipse;
        _state = _state with
        {
            InitialsTextBlock = initialsTextBlock,
            BadgeNumberTextBlock = badgeNumberTextBlock,
            BadgeGlyphIcon = badgeGlyphIcon,
            BadgingEllipse = badgingEllipse,
            BadgingBackgroundEllipse = badgingBackgroundEllipse,
        };

        UpdateBadge();
        UpdateIfReady();
    }

    /// <summary>Gets the side of the square a picture becomes after a size change.</summary>
    /// <param name="previous">The size before.</param>
    /// <param name="next">The size now.</param>
    /// <returns>The side, or <see langword="null"/> when neither dimension changed.</returns>
    internal static double? SquareSize(Size previous, Size next)
    {
        var widthChanged = !DoubleComparison.AreClose(next.Width, previous.Width);
        var heightChanged = !DoubleComparison.AreClose(next.Height, previous.Height);

        if (widthChanged)
        {
            return heightChanged ? Math.Min(next.Width, next.Height) : next.Width;
        }

        return heightChanged ? next.Height : null;
    }

    /// <summary>Gives the element equal sides after its size changed.</summary>
    /// <param name="element">The element.</param>
    /// <param name="previous">The size before the change.</param>
    /// <param name="next">The size after the change.</param>
    /// <remarks>A size that changed and changed back within one layout pass leaves the element alone.</remarks>
    internal static void KeepSquare(FrameworkElement element, Size previous, Size next)
    {
        if (SquareSize(previous, next) is not { } side)
        {
            return;
        }

        element.Height = side;
        element.Width = side;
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

        Unloaded -= OnUnloaded;
        SizeChanged -= OnSizeChanged;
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

            var badgeNumberTextBlock = _state.BadgeNumberTextBlock;
            if (badgeNumberTextBlock is not null)
            {
                badgeNumberTextBlock.Text = string.Empty;
            }

            var badgeGlyphIcon = _state.BadgeGlyphIcon;
            if (badgeGlyphIcon is not null)
            {
                badgeGlyphIcon.Glyph = string.Empty;
            }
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

        var badgeNumber = BadgeNumber;

        if (badgeNumber <= 0)
        {
            _ = VisualStateManager.GoToState(this, NoBadgeVisualState, false);
            _state.BadgeNumberTextBlock.Text = string.Empty;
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

        _ = VisualStateManager.GoToState(this, "BadgeWithoutImageSource", false);
        _state.BadgeGlyphIcon.Glyph = BadgeGlyph;
    }

    /// <summary>Updates Badging Image element.</summary>
    private void UpdateBadgeImageSource()
    {
        if (_state.BadgeImageBrush is null)
        {
            var badgeImageBrush = GetTemplateChild("BadgeImageBrush") as ImageBrush;
            _state = _state with { BadgeImageBrush = badgeImageBrush };
        }

        if (_state.BadgingEllipse is null || _state.BadgeImageBrush is null)
        {
            return;
        }

        _state.BadgeImageBrush.ImageSource = BadgeImageSource;
        _ = VisualStateManager.GoToState(this, "BadgeWithImageSource", false);
    }

    /// <summary>Keeps the picture square and adjusts the size of its initials and badge.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    private void OnSizeChanged(object sender, SizeChangedEventArgs args)
    {
        KeepSquare(this, args.PreviousSize, args.NewSize);

        // Calculate the FontSize of the control's text. Design guidelines have specified the
        // font size to be 42% of the container. Since it's circular, 42% of either Width or Height.
        // Note that we cap it to a minimum of 1, since a font size of less than 1 is an invalid value
        // that will result in a failure.
        var fontSize = Math.Max(1.0, Width * InitialsFontSizeRatio);

        var initialsTextBlock = _state.InitialsTextBlock;
        if (initialsTextBlock is not null)
        {
            initialsTextBlock.FontSize = fontSize;
        }

        UpdateBadgeSize(args.NewSize);
    }

    /// <summary>Updates the badge visual size for the control size.</summary>
    /// <param name="newControlSize">The new control size.</param>
    private void UpdateBadgeSize(Size newControlSize)
    {
        if (
            _state.BadgingEllipse is null
            || _state.BadgingBackgroundEllipse is null
            || _state.BadgeNumberTextBlock is null
            || _state.BadgeGlyphIcon is null)
        {
            return;
        }

        // Maintain badging circle and font size by enforcing the new size on both Width and Height.
        // Design guidelines have specified the font size to be 60% of the badging plate, and we want to keep
        // badging plate to be about 50% of the control so that don't block the initial/profile picture.
        var newSize = Math.Min(newControlSize.Width, newControlSize.Height);
        _state.BadgingEllipse.Height = newSize * BadgeSizeRatio;
        _state.BadgingEllipse.Width = newSize * BadgeSizeRatio;
        _state.BadgingBackgroundEllipse.Height = newSize * BadgeSizeRatio;
        _state.BadgingBackgroundEllipse.Width = newSize * BadgeSizeRatio;
        _state.BadgeNumberTextBlock.FontSize = Math.Max(1.0, _state.BadgingEllipse.Height * BadgeFontSizeRatio);
        _state.BadgeGlyphIcon.FontSize = Math.Max(1.0, _state.BadgingEllipse.Height * BadgeFontSizeRatio);
    }

    /// <summary>Disposes the picture when it leaves the visual tree.</summary>
    /// <param name="sender">The picture that unloaded.</param>
    /// <param name="e">The routed unload event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnUnloaded(object sender, RoutedEventArgs e) => Dispose();
}
