// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class PersonPicture
{
    /// <summary>Divisor used to evaluate plural resource suffixes.</summary>
    private const int PluralFormDivisor = 10;

    /// <summary>Start of the third plural resource range.</summary>
    private const int BadgeItemPluralThreeStart = 2;

    /// <summary>End of the second plural resource range.</summary>
    private const int BadgeItemPluralTwoEnd = 4;

    /// <summary>End of the fifth plural resource range.</summary>
    private const int BadgeItemPluralFiveEnd = 10;

    /// <summary>End of the sixth plural resource range.</summary>
    private const int BadgeItemPluralSixEnd = 19;

    /// <summary>Initials font size ratio relative to the picture width.</summary>
    private const double InitialsFontSizeRatio = 0.42;

    /// <summary>Badge ellipse size ratio relative to the picture size.</summary>
    private const double BadgeSizeRatio = 0.5;

    /// <summary>Badge text font size ratio relative to the badge ellipse height.</summary>
    private const double BadgeFontSizeRatio = 0.6;

    /// <summary>The visual state used when no badge is displayed.</summary>
    private const string NoBadgeVisualState = "NoBadge";

    /// <summary>Finds localized names for the picture and its badge.</summary>
    private static readonly ResourceAccessor ResourceAccessor = new(typeof(PersonPicture));

    /// <summary>The values that change while the instance is in use.</summary>
    private PersonPictureState _state;

    /// <summary>Prevents event handlers from being detached twice.</summary>
    private int _disposed;

    /// <summary>Disposes resources.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Returns class-specific automation peer.</summary>
    /// <returns>The automation peer.</returns>
    protected override AutomationPeer OnCreateAutomationPeer() => new PersonPictureAutomationPeer(this);

    /// <summary>Chooses the localized count wording for a badge.</summary>
    /// <param name="numericValue">The badge count used to select a plural form.</param>
    /// <returns>The localized badge text for the numeric value.</returns>
    private static string? GetLocalizedPluralBadgeItemStringResource(int numericValue)
    {
        var valueMod10 = numericValue % PluralFormDivisor;
        var resourceName = numericValue switch
        {
            1 => ResourceAccessor.BadgeItemSingular,
            BadgeItemPluralThreeStart => ResourceAccessor.BadgeItemPlural7,
            <= BadgeItemPluralTwoEnd => ResourceAccessor.BadgeItemPlural2,
            <= BadgeItemPluralFiveEnd => ResourceAccessor.BadgeItemPlural5,
            <= BadgeItemPluralSixEnd => ResourceAccessor.BadgeItemPlural6,
            _ when valueMod10 == 1 => ResourceAccessor.BadgeItemPlural1,
            _ when valueMod10 is >= BadgeItemPluralThreeStart and <= BadgeItemPluralTwoEnd =>
                ResourceAccessor.BadgeItemPlural3,
            _ => ResourceAccessor.BadgeItemPlural4,
        };

        return ResourceAccessor.GetLocalizedStringResource(resourceName);
    }

    /// <summary>Chooses explicit initials before those derived from the display name.</summary>
    /// <returns>The non-empty initials, or null if neither source supplies them.</returns>
    private string? GetInitials() =>
        CrissCross.ControlRules.PersonText.Initials(Initials, _state.DisplayNameInitials) is { Length: > 0 } shown ? shown : null;

    /// <summary>Reads the image to show for the person.</summary>
    /// <returns>The configured profile picture, or null if none is set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ImageSource? GetImageSource() => ProfilePicture;

    /// <summary>Refreshes the badge, initials, image or accessible name according to the property that changed.</summary>
    /// <param name="args">The property change data identifying which part to refresh.</param>
    private void PrivateOnPropertyChanged(DependencyPropertyChangedEventArgs args)
    {
        var property = args.Property;

        if (property == BadgeNumberProperty || property == BadgeGlyphProperty || property == BadgeImageSourceProperty)
        {
            UpdateBadge();
        }
        else if (property == BadgeTextProperty)
        {
            UpdateAutomationName();
        }
        else if (property == DisplayNameProperty)
        {
            OnDisplayNameChanged();
        }
        else if (property == ProfilePictureProperty || property == InitialsProperty || property == IsGroupProperty)
        {
            UpdateIfReady();
        }
    }

    /// <summary>Derives new initials from the display name and refreshes the picture.</summary>
    private void OnDisplayNameChanged()
    {
        var displayNameInitials = InitialsGeneratorExtensions.InitialsFromDisplayName(DisplayName);
        _state = _state with { DisplayNameInitials = displayNameInitials };

        UpdateIfReady();
    }

    /// <summary>Updates Control elements, if available, with the latest values.</summary>
    private void UpdateIfReady()
    {
        var initials = GetInitials();
        var imageSrc = GetImageSource();

        var templateSettings = TemplateSettings;
        templateSettings.ActualInitials = initials;
        if (imageSrc is not null)
        {
            var imageBrush = templateSettings.ActualImageBrush;
            if (imageBrush is null)
            {
                imageBrush = new ImageBrush { Stretch = Stretch.UniformToFill };
                templateSettings.ActualImageBrush = imageBrush;
            }

            imageBrush.ImageSource = imageSrc;
        }
        else
        {
            templateSettings.ActualImageBrush = null!;
        }

        // If the control is converted to 'Group-mode', we'll clear individual-specific information.
        // When IsGroup evaluates to false, we will restore state.
        if (IsGroup)
        {
            _ = VisualStateManager.GoToState(this, "Group", false);
        }
        else if (imageSrc is not null)
        {
            _ = VisualStateManager.GoToState(this, "Photo", false);
        }
        else if (!string.IsNullOrEmpty(initials))
        {
            _ = VisualStateManager.GoToState(this, nameof(Initials), false);
        }
        else
        {
            _ = VisualStateManager.GoToState(this, "NoPhotoOrInitials", false);
        }

        UpdateAutomationName();
    }

    /// <summary>Sets the UI Automation name for the control based on contact name and badge state.</summary>
    private void UpdateAutomationName()
    {
        // The AutomationName for the control is in the format: PersonName, BadgeInformation.
        // PersonName is set based on the name / initial properties in the order below.
        // if none exist, it defaults to "Person"
        var contactName = IsGroup switch
        {
            true => ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.GroupName),
            _ when !string.IsNullOrEmpty(DisplayName) => DisplayName,
            _ when !string.IsNullOrEmpty(Initials) => Initials,
            _ => ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.PersonName),
        };

        // BadgeInformation portion of the AutomationName is set to 'n items' if there is a BadgeNumber,
        // or 'icon' for BadgeGlyph or BadgeImageSource. If BadgeText is specified, it will override
        // the string 'items' or 'icon'
        var automationName = BadgeNumber switch
        {
            > 0 when !string.IsNullOrEmpty(BadgeText) => string.Format(
                CultureInfo.CurrentCulture,
                ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.BadgeItemTextOverride)!,
                contactName,
                BadgeNumber,
                BadgeText),
            > 0 => string.Format(CultureInfo.CurrentCulture, GetLocalizedPluralBadgeItemStringResource(BadgeNumber)!, contactName, BadgeNumber),
            _ when (!string.IsNullOrEmpty(BadgeGlyph) || BadgeImageSource is not null)
                    && !string.IsNullOrEmpty(BadgeText) => string.Format(
                CultureInfo.CurrentCulture,
                ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.BadgeIconTextOverride)!,
                contactName,
                BadgeText),
            _ when !string.IsNullOrEmpty(BadgeGlyph) || BadgeImageSource is not null => string.Format(
                CultureInfo.CurrentCulture,
                ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.BadgeIcon)!,
                contactName),
            _ => contactName,
        };

        AutomationProperties.SetName(this, automationName);
    }
}
