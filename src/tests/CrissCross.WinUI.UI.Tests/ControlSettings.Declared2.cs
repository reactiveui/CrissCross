// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;
using SymbolRegular = CrissCross.Reactive.WinUI.UI.Controls.SymbolRegular;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;
using SymbolRegular = CrissCross.WinUI.UI.Controls.SymbolRegular;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The settings that each control declares.</summary>
internal static partial class ControlSettings
{
    /// <summary>Changes the settings that ColorPicker declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfColorPicker(Controls.ColorPicker control)
    {
        Change(control.ShowAlpha, value => control.ShowAlpha = value, true, false, true);
        Change(control.A, value => control.A = value, Number, 0D);
        Change(control.R, value => control.R = value, Number, 0D);
        Change(control.G, value => control.G = value, Number, 0D);
        Change(control.B, value => control.B = value, Number, 0D);
    }

    /// <summary>Changes the settings that DataFilterPanel declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfDataFilterPanel(DataFilterPanel control)
    {
        Change(control.SearchText, value => control.SearchText = value, Word, string.Empty);
        Change(control.ResultCount, value => control.ResultCount = value, Number);
    }

    /// <summary>Changes the settings that DataPager declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfDataPager(DataPager control)
    {
        Change(control.SortKey, value => control.SortKey = value, Word, string.Empty);
        Change(control.SortDescending, value => control.SortDescending = value, true, false, true);
    }

    /// <summary>Changes the settings that DateTimeRangePicker declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfDateTimeRangePicker(DateTimeRangePicker control)
    {
        Change(control.Start, value => control.Start = value, new DateTimeOffset(DateTime.Today));
        Change(control.End, value => control.End = value, new DateTimeOffset(DateTime.Today));
        Change(control.SelectedPreset, value => control.SelectedPreset = value, Enum.GetValues<DateTimeRangePreset>());
        Change(control.RangeLabel, value => control.RangeLabel = value, Word, string.Empty);
        Change(control.ReferenceTime, value => control.ReferenceTime = value, new DateTimeOffset(DateTime.Today));
    }

    /// <summary>Changes the settings that GifImage declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfGifImage(GifImage control)
    {
        Change(control.Stretch, value => control.Stretch = value, Enum.GetValues<Stretch>());
        Change(control.StretchDirection, value => control.StretchDirection = value, Enum.GetValues<StretchDirection>());
        Change(control.AnimationSpeedRatio, value => control.AnimationSpeedRatio = value, Number, 0D);
        Change(control.AnimateInDesignMode, value => control.AnimateInDesignMode = value, true, false, true);
        Change(control.AutoStart, value => control.AutoStart = value, true, false, true);
    }

    /// <summary>Changes the settings that Image declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfImage(Controls.Image control)
    {
        Change(control.Stretch, value => control.Stretch = value, Enum.GetValues<Stretch>());
        Change(control.StretchDirection, value => control.StretchDirection = value, Enum.GetValues<StretchDirection>());
    }

    /// <summary>Changes the settings that InfoBadge declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfInfoBadge(Controls.InfoBadge control)
    {
        Change(control.Severity, value => control.Severity = value, Enum.GetValues<InfoBadgeSeverity>());
        Change(control.Value, value => control.Value = value, Word, string.Empty);
    }

    /// <summary>Changes the settings that NavigationVMBase declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfNavigationVMBase(NavigationVMBase control)
    {
        Change(control.IsExpanded, value => control.IsExpanded = value, true, false, true);
        Change(control.Filter, value => control.Filter = value, Word, string.Empty);
    }

    /// <summary>Changes the settings that NavigationView declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfNavigationView(Controls.NavigationView control)
    {
        Change(control.EnableDebugMessages, value => control.EnableDebugMessages = value, true, false, true);
        Change(control.Header, value => control.Header = value, Word);
        Change(control.HeaderVisibility, value => control.HeaderVisibility = value, Enum.GetValues<Visibility>());
        Change(control.AlwaysShowHeader, value => control.AlwaysShowHeader = value, true, false, true);
        Change(control.MenuItemsSource, value => control.MenuItemsSource = value, Word);
        Change(control.FooterMenuItemsSource, value => control.FooterMenuItemsSource = value, Word);
        Change(control.ContentOverlay, value => control.ContentOverlay = value, Word);
        Change(control.IsBackButtonVisible, value => control.IsBackButtonVisible = value, Enum.GetValues<Controls.NavigationViewBackButtonVisible>());
        Change(control.IsPaneToggleVisible, value => control.IsPaneToggleVisible = value, true, false, true);
        Change(control.IsPaneOpen, value => control.IsPaneOpen = value, true, false, true);
        Change(control.IsPaneVisible, value => control.IsPaneVisible = value, true, false, true);
        Change(control.OpenPaneLength, value => control.OpenPaneLength = value, Number, 0D);
        Change(control.CompactPaneLength, value => control.CompactPaneLength = value, Number, 0D);
        Change(control.PaneHeader, value => control.PaneHeader = value, Word);
        Change(control.PaneTitle, value => control.PaneTitle = value, Word, string.Empty);
        Change(control.PaneFooter, value => control.PaneFooter = value, Word);
        Change(control.PaneDisplayMode, value => control.PaneDisplayMode = value, Enum.GetValues<Controls.NavigationViewPaneDisplayMode>());
        Change(control.TransitionDuration, value => control.TransitionDuration = value, Number);
        Change(control.Transition, value => control.Transition = value, Enum.GetValues<Animations.Transition>());
        Change(control.FrameMargin, value => control.FrameMargin = value, new Thickness(Number));
    }

    /// <summary>Changes the settings that NavigationViewItemHeader declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfNavigationViewItemHeader(Controls.NavigationViewItemHeader control) =>
        Change(control.Text, value => control.Text = value, Word, string.Empty);

    /// <summary>Changes the settings that NumberPad declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfNumberPad(NumberPad control)
    {
        Change(control.HideMask, value => control.HideMask = value, true, false, true);
        Change(control.MaskColor, value => control.MaskColor = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.UseCrissCrossThemeManager, value => control.UseCrissCrossThemeManager = value, true, false, true);
    }

    /// <summary>Changes the settings that PasswordBox declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfPasswordBox(Controls.PasswordBox control)
    {
        Change(control.Password, value => control.Password = value, Word, string.Empty);
        Change(control.RevealButtonEnabled, value => control.RevealButtonEnabled = value, true, false, true);
        Change(control.MaxLength, value => control.MaxLength = value, Number);
        Change(control.IconPlacement, value => control.IconPlacement = value, Enum.GetValues<ElementPlacement>());
        Change(control.PlaceholderText, value => control.PlaceholderText = value, Word, string.Empty);
        Change(control.PlaceholderEnabled, value => control.PlaceholderEnabled = value, true, false, true);
        Change(control.ClearButtonEnabled, value => control.ClearButtonEnabled = value, true, false, true);
    }

    /// <summary>Changes the settings that PersonPicture declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfPersonPicture(Controls.PersonPicture control)
    {
        Change(control.BadgeGlyph, value => control.BadgeGlyph = value, Word, string.Empty);
        Change(control.BadgeNumber, value => control.BadgeNumber = value, Number);
        Change(control.BadgeText, value => control.BadgeText = value, Word, string.Empty);
        Change(control.DisplayName, value => control.DisplayName = value, Word, string.Empty);
        Change(control.Initials, value => control.Initials = value, Word, string.Empty);
        Change(control.IsGroup, value => control.IsGroup = value, true, false, true);
    }

    /// <summary>Changes the settings that ProgressRing declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfProgressRing(Controls.ProgressRing control)
    {
        Change(control.Progress, value => control.Progress = value, Number, 0D);
        Change(control.IsIndeterminate, value => control.IsIndeterminate = value, true, false, true);
        Change(control.IsActive, value => control.IsActive = value, true, false, true);
        Change(control.EngAngle, value => control.EngAngle = value, Number, 0D);
        Change(control.CoverRingVisibility, value => control.CoverRingVisibility = value, Enum.GetValues<Visibility>());
    }

    /// <summary>Changes the settings that PropertyGridLite declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfPropertyGridLite(PropertyGridLite control) =>
        Change(control.SearchText, value => control.SearchText = value, Word, string.Empty);

    /// <summary>Changes the settings that SearchBox declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfSearchBox(SearchBox control)
    {
        Change(control.Text, value => control.Text = value, Word, string.Empty);
        Change(control.PlaceholderText, value => control.PlaceholderText = value, Word, string.Empty);
    }

    /// <summary>Changes the settings that TextBlock declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfTextBlock(Controls.TextBlock control)
    {
        Change(control.FontTypography, value => control.FontTypography = value, Enum.GetValues<FontTypography>());
        Change(control.Appearance, value => control.Appearance = value, Enum.GetValues<TextColor>());
        Change(control.Text, value => control.Text = value, Word, string.Empty);
        Change(control.TextWrapping, value => control.TextWrapping = value, Enum.GetValues<TextWrapping>());
        Change(control.TextTrimming, value => control.TextTrimming = value, Enum.GetValues<TextTrimming>());
        Change(control.TextAlignment, value => control.TextAlignment = value, Enum.GetValues<TextAlignment>());
        Change(control.TextDecorations, value => control.TextDecorations = value, Enum.GetValues<Windows.UI.Text.TextDecorations>());
        Change(control.LineHeight, value => control.LineHeight = value, Number, 0D);
        Change(control.LineStackingStrategy, value => control.LineStackingStrategy = value, Enum.GetValues<LineStackingStrategy>());
        Change(control.MaxLines, value => control.MaxLines = value, Number);
        Change(control.IsTextSelectionEnabled, value => control.IsTextSelectionEnabled = value, true, false, true);
    }

    /// <summary>Changes the settings that ThemeSwitcher declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfThemeSwitcher(ThemeSwitcher control)
    {
        Change(control.SelectedChoice, value => control.SelectedChoice = value, Enum.GetValues<ThemeChoice>());
        Change(control.SystemChoice, value => control.SystemChoice = value, Enum.GetValues<ThemeChoice>());
        Change(control.SupportsHighContrast, value => control.SupportsHighContrast = value, true, false, true);
    }

    /// <summary>Changes the settings that ThumbRate declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfThumbRate(ThumbRate control) =>
        Change(control.State, value => control.State = value, Enum.GetValues<ThumbRateState>());

    /// <summary>Changes the settings that TitleBar declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfTitleBar(Controls.TitleBar control)
    {
        Change(control.ApplicationTheme, value => control.ApplicationTheme = value, Enum.GetValues<Appearance.ApplicationTheme>());
        Change(control.Title, value => control.Title = value, Word, string.Empty);
        Change(control.Header, value => control.Header = value, Word);
        Change(control.TitleContent, value => control.TitleContent = value, Word);
        Change(control.ButtonsForeground, value => control.ButtonsForeground = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.ButtonsBackground, value => control.ButtonsBackground = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.ForceShutdown, value => control.ForceShutdown = value, true, false, true);
        Change(control.ShowMaximize, value => control.ShowMaximize = value, true, false, true);
        Change(control.ShowMinimize, value => control.ShowMinimize = value, true, false, true);
        Change(control.ShowHelp, value => control.ShowHelp = value, true, false, true);
        Change(control.ShowClose, value => control.ShowClose = value, true, false, true);
        Change(control.CanMaximize, value => control.CanMaximize = value, true, false, true);
        Change(control.CloseWindowByDoubleClickOnIcon, value => control.CloseWindowByDoubleClickOnIcon = value, true, false, true);
    }

    /// <summary>Changes the settings that TreeGridHeader declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfTreeGridHeader(TreeGridHeader control)
    {
        Change(control.Title, value => control.Title = value, Word, string.Empty);
        Change(control.Group, value => control.Group = value, Word, string.Empty);
    }

    /// <summary>Changes the settings that DateTimePicker declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfDateTimePicker(DateTimePicker control)
    {
        Change(control.SelectedDate, value => control.SelectedDate = value, new DateTimeOffset(DateTime.Today));
        Change(control.DisplayDateStart, value => control.DisplayDateStart = value, new DateTimeOffset(DateTime.Today));
        Change(control.DisplayDateEnd, value => control.DisplayDateEnd = value, new DateTimeOffset(DateTime.Today));
    }

    /// <summary>Changes the settings that HueSlider declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfHueSlider(HueSlider control)
    {
        Change(control.Value, value => control.Value = value, Number, 0D);
        Change(control.SmallChange, value => control.SmallChange = value, Number, 0D);
    }

    /// <summary>Changes the settings that SquareSlider declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfSquareSlider(SquareSlider control)
    {
        Change(control.Hue, value => control.Hue = value, Number, 0D);
        Change(control.HeadX, value => control.HeadX = value, Number, 0D);
        Change(control.HeadY, value => control.HeadY = value, Number, 0D);
        Change(control.PickerType, value => control.PickerType = value, Enum.GetValues<PickerType>());
        Change(control.RangeX, value => control.RangeX = value, Number, 0D);
        Change(control.RangeY, value => control.RangeY = value, Number, 0D);
    }
}
