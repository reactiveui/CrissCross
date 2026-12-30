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
    /// <summary>Changes the settings that BezelRepeatButton declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfBezelRepeatButton(BezelRepeatButton control)
    {
        Change(control.GlareOpacityMask, value => control.GlareOpacityMask = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.PressedBrush, value => control.PressedBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
    }

    /// <summary>Changes the settings that VirtualizingGridView declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfVirtualizingGridView(VirtualizingGridView control)
    {
        Change(control.Orientation, value => control.Orientation = value, Enum.GetValues<Orientation>());
        Change(control.SpacingMode, value => control.SpacingMode = value, Enum.GetValues<SpacingMode>());
        Change(control.StretchItems, value => control.StretchItems = value, true, false, true);
    }

    /// <summary>Changes the settings that BezelButton declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfBezelButton(BezelButton control)
    {
        Change(control.GlareOpacityMask, value => control.GlareOpacityMask = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.PressedBrush, value => control.PressedBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
    }

    /// <summary>Changes the settings that BezelToggleButton declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfBezelToggleButton(BezelToggleButton control)
    {
        Change(control.GlareOpacityMask, value => control.GlareOpacityMask = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.MinorBackground1, value => control.MinorBackground1 = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.PressedBrush, value => control.PressedBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
    }

    /// <summary>Changes the settings that CalendarDatePicker declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfCalendarDatePicker(Controls.CalendarDatePicker control)
    {
        Change(control.IsTodayHighlighted, value => control.IsTodayHighlighted = value, true, false, true);
        Change(control.IsCalendarOpen, value => control.IsCalendarOpen = value, true, false, true);
        Change(control.FirstDayOfWeek, value => control.FirstDayOfWeek = value, Enum.GetValues<DayOfWeek>());
        Change(control.Date, value => control.Date = value, new DateTimeOffset(DateTime.Today));
    }

    /// <summary>Changes the settings that CommandButton declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfCommandButton(CommandButton control)
    {
        Change(control.State, value => control.State = value, Enum.GetValues<CommandButtonState>());
        Change(control.IsExecuting, value => control.IsExecuting = value, true, false, true);
        Change(control.Progress, value => control.Progress = value, Number, 0D);
        Change(control.ExecutingContent, value => control.ExecutingContent = value, Word);
        Change(control.ErrorContent, value => control.ErrorContent = value, Word);
    }

    /// <summary>Changes the settings that CommonRepeatButtonBase declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfCommonRepeatButtonBase(CommonRepeatButtonBase control)
    {
        Change(control.Delay, value => control.Delay = value, Number);
        Change(control.Interval, value => control.Interval = value, Number);
    }

    /// <summary>Changes the settings that DropDownButton declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfDropDownButton(Controls.DropDownButton control) =>
        Change(control.IsDropDownOpen, value => control.IsDropDownOpen = value, true, false, true);

    /// <summary>Changes the settings that HyperlinkButton declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfHyperlinkButton(Controls.HyperlinkButton control) =>
        Change(control.NavigateUri, value => control.NavigateUri = value, Word, string.Empty);

    /// <summary>Changes the settings that ListView declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfListView(Controls.ListView control) =>
        Change(control.ViewState, value => control.ViewState = value, Enum.GetValues<ListViewViewState>());

    /// <summary>Changes the settings that SplitButton declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfSplitButton(Controls.SplitButton control) =>
        Change(control.IsDropDownOpen, value => control.IsDropDownOpen = value, true, false, true);

    /// <summary>Changes the settings that TitleBarButton declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfTitleBarButton(TitleBarButton control) =>
        Change(control.ButtonType, value => control.ButtonType = value, Enum.GetValues<TitleBarButtonType>());

    /// <summary>Changes the settings that TreeViewItem declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfTreeViewItem(Controls.TreeViewItem control) =>
        Change(control.IconVisibility, value => control.IconVisibility = value, Enum.GetValues<Visibility>());

    /// <summary>Changes the settings that AppBarButton declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfAppBarButton(Controls.AppBarButton control)
    {
        Change(control.BackgroundGlyph, value => control.BackgroundGlyph = value, Word, string.Empty);
        Change(control.BackgroundGlyphFontSize, value => control.BackgroundGlyphFontSize = value, Number, 0D);
        Change(control.ElipseDiameter, value => control.ElipseDiameter = value, Number, 0D);
        Change(control.ForegroundGlyph, value => control.ForegroundGlyph = value, Word, string.Empty);
        Change(control.ForegroundGlyphColor, value => control.ForegroundGlyphColor = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.ForegroundGlyphFontSize, value => control.ForegroundGlyphFontSize = value, Number, 0D);
        Change(control.Icon, value => control.Icon = value, Enum.GetValues<AppBarIcons>());
        Change(control.IconHeight, value => control.IconHeight = value, Number, 0D);
        Change(control.IconWidth, value => control.IconWidth = value, Number, 0D);
    }

    /// <summary>Changes the settings that Button declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfButton(Controls.Button control)
    {
        Change(control.Appearance, value => control.Appearance = value, Enum.GetValues<ControlAppearance>());
        Change(control.MouseOverBackground, value => control.MouseOverBackground = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.MouseOverBorderBrush, value => control.MouseOverBorderBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.PressedForeground, value => control.PressedForeground = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.PressedBackground, value => control.PressedBackground = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.PressedBorderBrush, value => control.PressedBorderBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
    }

    /// <summary>Changes the settings that CardAction declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfCardAction(CardAction control) =>
        Change(control.IsChevronVisible, value => control.IsChevronVisible = value, true, false, true);

    /// <summary>Changes the settings that CardControl declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfCardControl(CardControl control) =>
        Change(control.Header, value => control.Header = value, Word);

    /// <summary>Changes the settings that CommonButtonBase declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfCommonButtonBase(CommonButtonBase control)
    {
        Change(control.FocusBorderThickness, value => control.FocusBorderThickness = value, new Thickness(Number));
        Change(control.FocusBrush, value => control.FocusBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.GlareBrush, value => control.GlareBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.MinorBorderBrush1, value => control.MinorBorderBrush1 = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.MinorBorderThickness1, value => control.MinorBorderThickness1 = value, new Thickness(Number));
    }

    /// <summary>Changes the settings that CommonToggleButtonBase declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfCommonToggleButtonBase(CommonToggleButtonBase control)
    {
        Change(control.FocusBorderThickness, value => control.FocusBorderThickness = value, new Thickness(Number));
        Change(control.FocusBrush, value => control.FocusBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.GlareBrush, value => control.GlareBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.MinorBorderBrush1, value => control.MinorBorderBrush1 = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.MinorBorderThickness1, value => control.MinorBorderThickness1 = value, new Thickness(Number));
    }

    /// <summary>Changes the settings that ListViewItem declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfListViewItem(Controls.ListViewItem control) =>
        Change(control.ViewState, value => control.ViewState = value, Enum.GetValues<ListViewViewState>());

    /// <summary>Changes the settings that NumericPushButton declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfNumericPushButton(NumericPushButton control)
    {
        Change(control.UseCrissCrossThemeManager, value => control.UseCrissCrossThemeManager = value, true, false, true);
        Change(control.DecimalPlaces, value => control.DecimalPlaces = value, Number);
        Change(control.ErrorText, value => control.ErrorText = value, Word, string.Empty);
        Change(control.ErrorVisible, value => control.ErrorVisible = value, Enum.GetValues<Visibility>());
        Change(control.MaskColor, value => control.MaskColor = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.Maximum, value => control.Maximum = value, Number, 0D);
        Change(control.Minimum, value => control.Minimum = value, Number, 0D);
        Change(control.Units, value => control.Units = value, Word, string.Empty);
        Change(control.UnitsOnNewLine, value => control.UnitsOnNewLine = value, true, false, true);
        Change(control.UseSeperateEditValue, value => control.UseSeperateEditValue = value, true, false, true);
        Change(control.UserChanged, value => control.UserChanged = value, true, false, true);
        Change(control.Value, value => control.Value = value, Number, 0D);
        Change(control.EditedValue, value => control.EditedValue = value, Number, 0D);
    }

    /// <summary>Changes the settings that ToggleButton declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfToggleButton(ToggleButton control) =>
        Change(control.ChevronSize, value => control.ChevronSize = value, Number, 0D);

    /// <summary>Changes the settings that ToggleSwitch declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfToggleSwitch(Controls.ToggleSwitch control)
    {
        Change(control.OffContent, value => control.OffContent = value, Word);
        Change(control.OnContent, value => control.OnContent = value, Word);
    }

    /// <summary>Changes the settings that HslColorSlider declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfHslColorSlider(UIExtensions.HslColorSlider control) =>
        Change(control.SliderHslType, value => control.SliderHslType = value, Word, string.Empty);

    /// <summary>Changes the settings that HsvColorSlider declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfHsvColorSlider(UIExtensions.HsvColorSlider control) =>
        Change(control.SliderHsvType, value => control.SliderHsvType = value, Word, string.Empty);

    /// <summary>Changes the settings that RgbColorSlider declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfRgbColorSlider(UIExtensions.RgbColorSlider control) =>
        Change(control.SliderArgbType, value => control.SliderArgbType = value, Word, string.Empty);

    /// <summary>Changes the settings that CardExpander declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfCardExpander(CardExpander control) =>
        Change(control.ContentPadding, value => control.ContentPadding = value, new Thickness(Number));

    /// <summary>Changes the settings that DynamicScrollViewer declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfDynamicScrollViewer(DynamicScrollViewer control)
    {
        Change(control.IsScrollingVertically, value => control.IsScrollingVertically = value, true, false, true);
        Change(control.IsScrollingHorizontally, value => control.IsScrollingHorizontally = value, true, false, true);
        Change(control.MinimalChange, value => control.MinimalChange = value, Number, 0D);
        Change(control.Timeout, value => control.Timeout = value, Number);
    }

    /// <summary>Changes the settings that FluentNavigationWindowChrome declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfFluentNavigationWindowChrome(FluentNavigationWindowChrome control)
    {
        Change(control.TitleContent, value => control.TitleContent = value, Word);
        Change(control.TitleHeader, value => control.TitleHeader = value, Word);
        Change(control.TopContent, value => control.TopContent = value, Word);
        Change(control.LeftContent, value => control.LeftContent = value, Word);
        Change(control.RightContent, value => control.RightContent = value, Word);
        Change(control.BottomContent, value => control.BottomContent = value, Word);
        Change(control.ShowMaximize, value => control.ShowMaximize = value, true, false, true);
        Change(control.ShowMinimize, value => control.ShowMinimize = value, true, false, true);
        Change(control.ShowHelp, value => control.ShowHelp = value, true, false, true);
        Change(control.ShowClose, value => control.ShowClose = value, true, false, true);
    }

    /// <summary>Changes the settings that MessageBoxChrome declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfMessageBoxChrome(MessageBoxChrome control)
    {
        Change(control.ShowTitle, value => control.ShowTitle = value, true, false, true);
        Change(control.PrimaryButtonText, value => control.PrimaryButtonText = value, Word, string.Empty);
        Change(control.SecondaryButtonText, value => control.SecondaryButtonText = value, Word, string.Empty);
        Change(control.CloseButtonText, value => control.CloseButtonText = value, Word, string.Empty);
        Change(control.PrimaryButtonAppearance, value => control.PrimaryButtonAppearance = value, Enum.GetValues<ControlAppearance>());
        Change(control.SecondaryButtonAppearance, value => control.SecondaryButtonAppearance = value, Enum.GetValues<ControlAppearance>());
        Change(control.CloseButtonAppearance, value => control.CloseButtonAppearance = value, Enum.GetValues<ControlAppearance>());
        Change(control.IsSecondaryButtonEnabled, value => control.IsSecondaryButtonEnabled = value, true, false, true);
        Change(control.IsPrimaryButtonEnabled, value => control.IsPrimaryButtonEnabled = value, true, false, true);
    }

    /// <summary>Changes the settings that NavigationViewContentPresenter declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfNavigationViewContentPresenter(NavigationViewContentPresenter control)
    {
        Change(control.TransitionDuration, value => control.TransitionDuration = value, Number);
        Change(control.Transition, value => control.Transition = value, Enum.GetValues<Animations.Transition>());
    }

    /// <summary>Changes the settings that NavigationViewItem declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfNavigationViewItem(Controls.NavigationViewItem control)
    {
        Change(control.MenuItemsSource, value => control.MenuItemsSource = value, Word);
        Change(control.IsActive, value => control.IsActive = value, true, false, true);
        Change(control.IsExpanded, value => control.IsExpanded = value, true, false, true);
        Change(control.IsPaneOpen, value => control.IsPaneOpen = value, true, false, true);
        Change(control.TargetPageTag, value => control.TargetPageTag = value, Word, string.Empty);
        Change(control.TargetHostName, value => control.TargetHostName = value, Word, string.Empty);
        Change(control.IsMenuElement, value => control.IsMenuElement = value, true, false, true);
        Change(control.NavigationCacheMode, value => control.NavigationCacheMode = value, Enum.GetValues<NavigationCacheMode>());
    }

    /// <summary>Changes the settings that NumberBox declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfNumberBox(Controls.NumberBox control)
    {
        Change(control.Value, value => control.Value = value, Number, 0D);
        Change(control.MaxDecimalPlaces, value => control.MaxDecimalPlaces = value, Number);
        Change(control.SmallChange, value => control.SmallChange = value, Number, 0D);
        Change(control.LargeChange, value => control.LargeChange = value, Number, 0D);
        Change(control.Maximum, value => control.Maximum = value, Number, 0D);
        Change(control.Minimum, value => control.Minimum = value, Number, 0D);
        Change(control.AcceptsExpression, value => control.AcceptsExpression = value, true, false, true);
        Change(control.SpinButtonPlacementMode, value => control.SpinButtonPlacementMode = value, Enum.GetValues<Controls.NumberBoxSpinButtonPlacementMode>());
        Change(control.ValidationMode, value => control.ValidationMode = value, Enum.GetValues<Controls.NumberBoxValidationMode>());
    }

    /// <summary>Changes the settings that TimePicker declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfTimePicker(Controls.TimePicker control)
    {
        Change(control.Header, value => control.Header = value, Word);
        Change(control.Time, value => control.Time = value, TimeSpan.FromMilliseconds(Number));
        Change(control.SelectedTime, value => control.SelectedTime = value, TimeSpan.FromMilliseconds(Number));
        Change(control.MinuteIncrement, value => control.MinuteIncrement = value, Number);
        Change(control.ClockIdentifier, value => control.ClockIdentifier = value, Enum.GetValues<ClockIdentifier>());
    }

    /// <summary>Changes the settings that ModernWindowChrome declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfModernWindowChrome(ModernWindowChrome control)
    {
        Change(control.AppBarEnabled, value => control.AppBarEnabled = value, true, false, true);
        Change(control.BackgroundContent, value => control.BackgroundContent = value, Word);
        Change(control.IsTitleVisible, value => control.IsTitleVisible = value, true, false, true);
        Change(control.MainMenuVisible, value => control.MainMenuVisible = value, Enum.GetValues<Visibility>());
        Change(control.MainTitle, value => control.MainTitle = value, Word, string.Empty);
        Change(control.NavBarBackButtonVisible, value => control.NavBarBackButtonVisible = value, Enum.GetValues<Visibility>());
        Change(control.NavBarLogoVisible, value => control.NavBarLogoVisible = value, Enum.GetValues<Visibility>());
        Change(control.NavBarVisible, value => control.NavBarVisible = value, Enum.GetValues<Visibility>());
        Change(control.TitleMargin, value => control.TitleMargin = value, new Thickness(Number));
    }

    /// <summary>Changes the settings that PortableColorPicker declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfPortableColorPicker(PortableColorPicker control)
    {
        Change(control.SmallChange, value => control.SmallChange = value, Number, 0D);
        Change(control.ShowAlpha, value => control.ShowAlpha = value, true, false, true);
        Change(control.PickerType, value => control.PickerType = value, Enum.GetValues<PickerType>());
    }

    /// <summary>Changes the settings that StandardColorPicker declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfStandardColorPicker(StandardColorPicker control)
    {
        Change(control.SmallChange, value => control.SmallChange = value, Number, 0D);
        Change(control.ShowAlpha, value => control.ShowAlpha = value, true, false, true);
        Change(control.ShowHex, value => control.ShowHex = value, Enum.GetValues<Visibility>());
        Change(control.ShowSliders, value => control.ShowSliders = value, Enum.GetValues<Visibility>());
        Change(control.ShowColorSwap, value => control.ShowColorSwap = value, Enum.GetValues<Visibility>());
        Change(control.ShowPickerType, value => control.ShowPickerType = value, Enum.GetValues<Visibility>());
        Change(control.PickerType, value => control.PickerType = value, Enum.GetValues<PickerType>());
    }

    /// <summary>Changes the settings that PreviewColorSlider declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfPreviewColorSlider(UIExtensions.PreviewColorSlider control) =>
        Change(control.SmallChangeBindable, value => control.SmallChangeBindable = value, Number, 0D);

    /// <summary>Changes the settings that AlphaSlider declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfAlphaSlider(AlphaSlider control) =>
        Change(control.SmallChange, value => control.SmallChange = value, Number, 0D);

    /// <summary>Changes the settings that ColorSliders declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfColorSliders(ColorSliders control)
    {
        Change(control.SmallChange, value => control.SmallChange = value, Number, 0D);
        Change(control.ShowAlpha, value => control.ShowAlpha = value, true, false, true);
    }

    /// <summary>Changes the settings that AlarmBanner declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfAlarmBanner(AlarmBanner control)
    {
        Change(control.IsActive, value => control.IsActive = value, true, false, true);
        Change(control.IsClosable, value => control.IsClosable = value, true, false, true);
        Change(control.Message, value => control.Message = value, Word, string.Empty);
        Change(control.Severity, value => control.Severity = value, Enum.GetValues<Controls.InfoBarSeverity>());
        Change(control.AcknowledgeText, value => control.AcknowledgeText = value, Word, string.Empty);
        Change(control.IsAcknowledgeVisible, value => control.IsAcknowledgeVisible = value, true, false, true);
    }

    /// <summary>Changes the settings that AutoSuggestBox declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfAutoSuggestBox(Controls.AutoSuggestBox control)
    {
        Change(control.IsSuggestionListOpen, value => control.IsSuggestionListOpen = value, true, false, true);
        Change(control.Text, value => control.Text = value, Word, string.Empty);
        Change(control.PlaceholderText, value => control.PlaceholderText = value, Word, string.Empty);
        Change(control.MaxSuggestionListHeight, value => control.MaxSuggestionListHeight = value, Number, 0D);
        Change(control.UpdateTextOnSelect, value => control.UpdateTextOnSelect = value, true, false, true);
    }

    /// <summary>Changes the settings that BBCodeBlock declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfBBCodeBlock(BBCodeBlock control)
    {
        Change(control.BBCode, value => control.BBCode = value, Word, string.Empty);
        Change(control.CommandParameter, value => control.CommandParameter = value, Word);
        Change(control.OpenExternalLinks, value => control.OpenExternalLinks = value, true, false, true);
        Change(control.AllowRemoteImages, value => control.AllowRemoteImages = value, true, false, true);
    }

    /// <summary>Changes the settings that Badge declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfBadge(Badge control) =>
        Change(control.Appearance, value => control.Appearance = value, Enum.GetValues<ControlAppearance>());

    /// <summary>Changes the settings that BreadcrumbBarItem declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfBreadcrumbBarItem(Controls.BreadcrumbBarItem control)
    {
        Change(control.IconMargin, value => control.IconMargin = value, new Thickness(Number));
        Change(control.IsLast, value => control.IsLast = value, true, false, true);
    }

    /// <summary>Changes the settings that BusyOverlay declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfBusyOverlay(BusyOverlay control) =>
        Change(control.IsBusy, value => control.IsBusy = value, true, false, true);

    /// <summary>Changes the settings that Calendar declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfCalendar(Calendar control) =>
        Change(control.SelectedDate, value => control.SelectedDate = value, new DateTimeOffset(DateTime.Today));

    /// <summary>Changes the settings that Card declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfCard(Card control)
    {
        Change(control.Footer, value => control.Footer = value, Word);
        Change(control.Header, value => control.Header = value, Word);
    }

    /// <summary>Changes the settings that ChipGroup declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfChipGroup(ChipGroup control) =>
        Change(control.SelectionMode, value => control.SelectionMode = value, Enum.GetValues<ChipGroupSelectionMode>());

    /// <summary>Changes the settings that ContentDialog declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfContentDialog(Controls.ContentDialog control)
    {
        Change(control.Title, value => control.Title = value, Word);
        Change(control.DialogMaxWidth, value => control.DialogMaxWidth = value, Number, 0D);
        Change(control.DialogMaxHeight, value => control.DialogMaxHeight = value, Number, 0D);
        Change(control.DialogMargin, value => control.DialogMargin = value, new Thickness(Number));
        Change(control.PrimaryButtonText, value => control.PrimaryButtonText = value, Word, string.Empty);
        Change(control.SecondaryButtonText, value => control.SecondaryButtonText = value, Word, string.Empty);
        Change(control.CloseButtonText, value => control.CloseButtonText = value, Word, string.Empty);
        Change(control.IsPrimaryButtonEnabled, value => control.IsPrimaryButtonEnabled = value, true, false, true);
        Change(control.IsSecondaryButtonEnabled, value => control.IsSecondaryButtonEnabled = value, true, false, true);
        Change(control.PrimaryButtonAppearance, value => control.PrimaryButtonAppearance = value, Enum.GetValues<ControlAppearance>());
        Change(control.SecondaryButtonAppearance, value => control.SecondaryButtonAppearance = value, Enum.GetValues<ControlAppearance>());
        Change(control.CloseButtonAppearance, value => control.CloseButtonAppearance = value, Enum.GetValues<ControlAppearance>());
        Change(control.DefaultButton, value => control.DefaultButton = value, Enum.GetValues<ContentDialogButton>());
        Change(control.IsFooterVisible, value => control.IsFooterVisible = value, true, false, true);
    }

    /// <summary>Changes the settings that DynamicScrollBar declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfDynamicScrollBar(DynamicScrollBar control)
    {
        Change(control.IsScrolling, value => control.IsScrolling = value, true, false, true);
        Change(control.IsInteracted, value => control.IsInteracted = value, true, false, true);
        Change(control.Timeout, value => control.Timeout = value, Number);
        Change(control.Orientation, value => control.Orientation = value, Enum.GetValues<Orientation>());
        Change(control.ViewportSize, value => control.ViewportSize = value, Number, 0D);
    }

    /// <summary>Changes the settings that Flyout declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfFlyout(Controls.Flyout control)
    {
        Change(control.IsOpen, value => control.IsOpen = value, true, false, true);
        Change(control.Placement, value => control.Placement = value, Enum.GetValues<Microsoft.UI.Xaml.Controls.Primitives.PlacementMode>());
    }

    /// <summary>Changes the settings that GroupBox declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfGroupBox(GroupBox control) =>
        Change(control.Header, value => control.Header = value, Word);

    /// <summary>Changes the settings that InfoBar declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfInfoBar(Controls.InfoBar control)
    {
        Change(control.IsClosable, value => control.IsClosable = value, true, false, true);
        Change(control.IsOpen, value => control.IsOpen = value, true, false, true);
        Change(control.Title, value => control.Title = value, Word, string.Empty);
        Change(control.Message, value => control.Message = value, Word, string.Empty);
        Change(control.Severity, value => control.Severity = value, Enum.GetValues<Controls.InfoBarSeverity>());
    }

    /// <summary>Changes the settings that NavigationUserControl declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfNavigationUserControl(NavigationUserControl control)
    {
        Change(control.NavigateBackIsEnabled, value => control.NavigateBackIsEnabled = value, true, false, true);
        Change(control.Transition, value => control.Transition = value, Enum.GetValues<TransitionType>());
    }

    /// <summary>Changes the settings that PassiveScrollViewer declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfPassiveScrollViewer(IPassiveScrollViewer control)
    {
        Change(control.IsScrollSpillEnabled, value => control.IsScrollSpillEnabled = value, true, false, true);
        Change(control.VerticalScrollBarVisibility, value => control.VerticalScrollBarVisibility = value, Enum.GetValues<ScrollBarVisibility>());
        Change(control.HorizontalScrollBarVisibility, value => control.HorizontalScrollBarVisibility = value, Enum.GetValues<ScrollBarVisibility>());
        Change(control.VerticalScrollMode, value => control.VerticalScrollMode = value, Enum.GetValues<ScrollMode>());
        Change(control.HorizontalScrollMode, value => control.HorizontalScrollMode = value, Enum.GetValues<ScrollMode>());
    }

    /// <summary>Changes the settings that RaisedBorder declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfRaisedBorder(RaisedBorder control)
    {
        Change(control.GlareBrush, value => control.GlareBrush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.GlareOpacityMask, value => control.GlareOpacityMask = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.MinorBorderBrush1, value => control.MinorBorderBrush1 = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.MinorBorderThickness1, value => control.MinorBorderThickness1 = value, new Thickness(Number));
    }

    /// <summary>Changes the settings that RatingControl declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfRatingControl(Controls.RatingControl control)
    {
        Change(control.Value, value => control.Value = value, Number, 0D);
        Change(control.MaxRating, value => control.MaxRating = value, Number);
        Change(control.HalfStarEnabled, value => control.HalfStarEnabled = value, true, false, true);
    }

    /// <summary>Changes the settings that ReactiveFormField declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfReactiveFormField(ReactiveFormField control)
    {
        Change(control.Header, value => control.Header = value, Word);
        Change(control.HelperText, value => control.HelperText = value, Word, string.Empty);
        Change(control.FieldKey, value => control.FieldKey = value, Word, string.Empty);
        Change(control.State, value => control.State = value, Enum.GetValues<FormFieldState>());
        Change(control.IsRequired, value => control.IsRequired = value, true, false, true);
    }

    /// <summary>Changes the settings that RichTextBox declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfRichTextBox(RichTextBox control) =>
        Change(control.IsTextSelectionEnabled, value => control.IsTextSelectionEnabled = value, true, false, true);

    /// <summary>Changes the settings that SegmentedControl declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfSegmentedControl(SegmentedControl control) =>
        Change(control.SelectedKey, value => control.SelectedKey = value, Word, string.Empty);

    /// <summary>Changes the settings that Snackbar declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfSnackbar(Snackbar control)
    {
        Change(control.IsCloseButtonEnabled, value => control.IsCloseButtonEnabled = value, true, false, true);
        Change(control.IsShown, value => control.IsShown = value, true, false, true);
        Change(control.Timeout, value => control.Timeout = value, TimeSpan.FromMilliseconds(Number));
        Change(control.Title, value => control.Title = value, Word);
        Change(control.Appearance, value => control.Appearance = value, Enum.GetValues<ControlAppearance>());
        Change(control.ContentForeground, value => control.ContentForeground = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
    }

    /// <summary>Changes the settings that Stepper declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfStepper(Stepper control) =>
        Change(control.CurrentKey, value => control.CurrentKey = value, Word, string.Empty);

    /// <summary>Changes the settings that TextBox declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfTextBox(Controls.TextBox control)
    {
        Change(control.IconPlacement, value => control.IconPlacement = value, Enum.GetValues<ElementPlacement>());
        Change(control.PlaceholderEnabled, value => control.PlaceholderEnabled = value, true, false, true);
        Change(control.ClearButtonEnabled, value => control.ClearButtonEnabled = value, true, false, true);
        Change(control.IsTextSelectionEnabled, value => control.IsTextSelectionEnabled = value, true, false, true);
    }

    /// <summary>Changes the settings that VirtualizingItemsControl declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfVirtualizingItemsControl(VirtualizingItemsControl control) =>
        Change(control.CacheLengthUnit, value => control.CacheLengthUnit = value, Enum.GetValues<VirtualizationCacheLengthUnit>());

    /// <summary>Changes the settings that WindowChrome declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfWindowChrome(WindowChrome control) =>
        Change(control.Title, value => control.Title = value, Word, string.Empty);

    /// <summary>Changes the settings that DualPickerControlBase declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfDualPickerControlBase(DualPickerControlBase control) =>
        Change(control.UseHintColor, value => control.UseHintColor = value, true, false, true);

    /// <summary>Changes the settings that HexColorTextBox declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfHexColorTextBox(HexColorTextBox control) =>
        Change(control.ShowAlpha, value => control.ShowAlpha = value, true, false, true);

    /// <summary>Changes the settings that SquarePicker declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfSquarePicker(SquarePicker control)
    {
        Change(control.PickerType, value => control.PickerType = value, Enum.GetValues<PickerType>());
        Change(control.SmallChange, value => control.SmallChange = value, Number, 0D);
        Change(control.SquareX, value => control.SquareX = value, Number, 0D);
        Change(control.SquareY, value => control.SquareY = value, Number, 0D);
    }

    /// <summary>Changes the settings that AppBar declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfAppBar(AppBar control) =>
        Change(control.AppBarEnabled, value => control.AppBarEnabled = value, true, false, true);

    /// <summary>Changes the settings that Alarms declares.</summary>
    /// <param name="control">The control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeOfAlarms(Alarms control) =>
        Change(control.AlarmItems, value => control.AlarmItems = value, Word);

    /// <summary>Changes the settings that CardColor declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfCardColor(CardColor control)
    {
        Change(control.Title, value => control.Title = value, Word, string.Empty);
        Change(control.Subtitle, value => control.Subtitle = value, Word, string.Empty);
        Change(control.SubtitleFontSize, value => control.SubtitleFontSize = value, Number, 0D);
        Change(control.Brush, value => control.Brush = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
    }

    /// <summary>Changes the settings that CheckBoxModern declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfCheckBoxModern(CheckBoxModern control)
    {
        Change(control.AutoTextFontSize, value => control.AutoTextFontSize = value, true, false, true);
        Change(control.BoxSize, value => control.BoxSize = value, Number, 0D);
        Change(control.CheckBackground, value => control.CheckBackground = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.IsCheckedBackground, value => control.IsCheckedBackground = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.CheckBoxTickFontSize, value => control.CheckBoxTickFontSize = value, Number, 0D);
        Change(control.Checked, value => control.Checked = value, true, false, true);
        Change(control.CheckedSymbol, value => control.CheckedSymbol = value, Enum.GetValues<Icons>());
        Change(control.CommandParameter, value => control.CommandParameter = value, Word);
        Change(control.DisabledState, value => control.DisabledState = value, Enum.GetValues<DisabledState>());
        Change(control.DockSide, value => control.DockSide = value, Enum.GetValues<Dock>());
        Change(control.RadioButtonStyle, value => control.RadioButtonStyle = value, true, false, true);
        Change(control.Stroke, value => control.Stroke = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.StrokeThickness, value => control.StrokeThickness = value, Number, 0D);
        Change(control.Text, value => control.Text = value, Word, string.Empty);
        Change(control.TriggerDisabled, value => control.TriggerDisabled = value, true, false, true);
        Change(control.UncheckedSymbol, value => control.UncheckedSymbol = value, Enum.GetValues<Icons>());
    }

    /// <summary>Changes the settings that Chip declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfChip(Chip control)
    {
        Change(control.Text, value => control.Text = value, Word, string.Empty);
        Change(control.Icon, value => control.Icon = value, Word);
        Change(control.IsSelected, value => control.IsSelected = value, true, false, true);
        Change(control.IsRemovable, value => control.IsRemovable = value, true, false, true);
    }

    /// <summary>Changes the settings that CircularGauge declares.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeOfCircularGauge(CircularGauge control)
    {
        Change(control.AboveOptimalRangeColor, value => control.AboveOptimalRangeColor = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.BelowOptimalRangeColor, value => control.BelowOptimalRangeColor = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.Decimals, value => control.Decimals = value, Number);
        Change(control.DetectionTimeOut, value => control.DetectionTimeOut = value, Number);
        Change(control.DetectValueOrError, value => control.DetectValueOrError = value, true, false, true);
        Change(control.DialText, value => control.DialText = value, Word, string.Empty);
        Change(control.DialTextFontSize, value => control.DialTextFontSize = value, Number, 0D);
        Change(control.ValueTextFontSize, value => control.ValueTextFontSize = value, Number, 0D);
        Change(control.DialTextOffset, value => control.DialTextOffset = value, Number, 0D);
        Change(control.DisplayAlignment, value => control.DisplayAlignment = value, Enum.GetValues<TextAlignment>());
        Change(control.DisplayValue, value => control.DisplayValue = value, Enum.GetValues<Visibility>());
        Change(control.Error, value => control.Error = value, true, false, true);
        Change(control.ImageOffset, value => control.ImageOffset = value, Number, 0D);
        Change(control.MajorDivisionsCount, value => control.MajorDivisionsCount = value, Number, 0D);
        Change(control.MaxValue, value => control.MaxValue = value, Number, 0D);
        Change(control.MinorDivisionsCount, value => control.MinorDivisionsCount = value, Number, 0D);
        Change(control.MinValue, value => control.MinValue = value, Number, 0D);
        Change(control.OptimalRangeColor, value => control.OptimalRangeColor = value, new SolidColorBrush(Microsoft.UI.Colors.Red));
        Change(control.OptimalRangeEndValue, value => control.OptimalRangeEndValue = value, Number, 0D);
        Change(control.OptimalRangeStartValue, value => control.OptimalRangeStartValue = value, Number, 0D);
        Change(control.PointerCapRadius, value => control.PointerCapRadius = value, Number, 0D);
        Change(control.PointerLength, value => control.PointerLength = value, Number, 0D);
        Change(control.PointerThickness, value => control.PointerThickness = value, Number, 0D);
        Change(control.Radius, value => control.Radius = value, Number, 0D);
        Change(control.RangeIndicatorLightOffset, value => control.RangeIndicatorLightOffset = value, Number, 0D);
        Change(control.RangeIndicatorLightRadius, value => control.RangeIndicatorLightRadius = value, Number, 0D);
        Change(control.RangeIndicatorLightVisible, value => control.RangeIndicatorLightVisible = value, Enum.GetValues<Visibility>());
        Change(control.RangeIndicatorRadius, value => control.RangeIndicatorRadius = value, Number, 0D);
        Change(control.RangeIndicatorThickness, value => control.RangeIndicatorThickness = value, Number, 0D);
        Change(control.ResetPointerOnStartUp, value => control.ResetPointerOnStartUp = value, true, false, true);
        Change(control.ScaleLabelFontSize, value => control.ScaleLabelFontSize = value, Number, 0D);
        Change(control.ScaleLabelRadius, value => control.ScaleLabelRadius = value, Number, 0D);
        Change(control.ScaleRadius, value => control.ScaleRadius = value, Number, 0D);
        Change(control.ScaleStartAngle, value => control.ScaleStartAngle = value, Number, 0D);
        Change(control.ScaleSweepAngle, value => control.ScaleSweepAngle = value, Number, 0D);
        Change(control.ScaleValuePrecision, value => control.ScaleValuePrecision = value, Number);
        Change(control.ShowError, value => control.ShowError = value, Enum.GetValues<Visibility>());
        Change(control.Unit, value => control.Unit = value, Word, string.Empty);
        Change(control.Value, value => control.Value = value, Number, 0D);
    }
}
