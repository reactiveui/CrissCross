// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The plain table of styled properties: owner, default and whether a change asks for a new measure.</summary>
internal static class StyledPropertyTable
{
    /// <summary>A default several rows share.</summary>
    private const string TextTrue = "True";

    /// <summary>A default several rows share.</summary>
    private const string TextFalse = "False";

    /// <summary>A default several rows share.</summary>
    private const string Text1 = "1";

    /// <summary>A default several rows share.</summary>
    private const string TextRed = "Red";

    /// <summary>A default several rows share.</summary>
    private const string Text0 = "0";

    /// <summary>A default several rows share.</summary>
    private const string TextPrimary = "Primary";

    /// <summary>A default several rows share.</summary>
    private const string Text2222 = "2,2,2,2";

    /// <summary>A default several rows share.</summary>
    private const string TextOrange = "Orange";

    /// <summary>A default several rows share.</summary>
    private const string Text3333 = "3,3,3,3";

    /// <summary>A default several rows share.</summary>
    private const string Text0000 = "0,0,0,0";

    /// <summary>A default several rows share.</summary>
    private const string TextWhite = "White";

    /// <summary>A default several rows share.</summary>
    private const string TextBlack = "Black";

    /// <summary>A default several rows share.</summary>
    private const string TextTransparent = "Transparent";

    /// <summary>A default several rows share.</summary>
    private const string TextSecondary = "Secondary";

    /// <summary>A default several rows share.</summary>
    private const string TextInfinity = "Infinity";

    /// <summary>A default several rows share.</summary>
    private const string TextNormal = "Normal";

    /// <summary>The day the picker starts its week on, fixed from the culture when the control type is first used.</summary>
    private static readonly string FirstDay = CalendarDatePicker.FirstDayOfWeekProperty.GetDefaultValue(typeof(CalendarDatePicker)).ToString();

    /// <summary>Gets every row.</summary>
    /// <returns>The rows.</returns>
    internal static StyledPropertyRow[] Rows() =>
        [
            .. Group1(),
            .. Group2(),
            .. Group3(),
            .. Group4(),
            .. Group5(),
            .. Group6(),
            .. Group7(),
            .. Group8(),
        ];

    /// <summary>Gets the rows of group 1.</summary>
    /// <returns>Those rows.</returns>
    private static StyledPropertyRow[] Group1() =>
    [
        new(AlarmBanner.AcknowledgeTextProperty, typeof(AlarmBanner), static () => new AlarmBanner(), static c => ((AlarmBanner)c).AcknowledgeText, "Acknowledge", false),
        new(AlarmBanner.IsAcknowledgeVisibleProperty, typeof(AlarmBanner), static () => new AlarmBanner(), static c => ((AlarmBanner)c).IsAcknowledgeVisible, TextTrue, false),
        new(AlarmBanner.IsActiveProperty, typeof(AlarmBanner), static () => new AlarmBanner(), static c => ((AlarmBanner)c).IsActive, TextFalse, false),
        new(AlarmBanner.IsClosableProperty, typeof(AlarmBanner), static () => new AlarmBanner(), static c => ((AlarmBanner)c).IsClosable, TextTrue, false),
        new(AlarmBanner.MessageProperty, typeof(AlarmBanner), static () => new AlarmBanner(), static c => ((AlarmBanner)c).Message, string.Empty, false),
        new(AlarmBanner.SeverityProperty, typeof(AlarmBanner), static () => new AlarmBanner(), static c => ((AlarmBanner)c).Severity, "Error", false),
        new(Alarms.AlarmItemsProperty, typeof(Alarms), static () => new Alarms(), static c => ((Alarms)c).AlarmItems, null, false),
        new(AlphaSlider.AlphaProperty, typeof(AlphaSlider), static () => new AlphaSlider(), static c => ((AlphaSlider)c).Alpha, Text1, false),
        new(AlphaSlider.ColorProperty, typeof(AlphaSlider), static () => new AlphaSlider(), static c => ((AlphaSlider)c).Color, TextRed, false),
        new(AppBar.AppBarEnabledProperty, typeof(AppBar), static () => new AppBar(), static c => ((AppBar)c).AppBarEnabled, TextTrue, false),
        new(AppBar.AppBarHeightProperty, typeof(AppBar), static () => new AppBar(), static c => ((AppBar)c).AppBarHeight, "88", false),
        new(AppBar.AppBarIsStickyProperty, typeof(AppBar), static () => new AppBar(), static c => ((AppBar)c).AppBarIsSticky, TextFalse, false),
        new(AppBar.IsOpenProperty, typeof(AppBar), static () => new AppBar(), static c => ((AppBar)c).IsOpen, TextFalse, false),
        new(AppBarButton.BackgroundGlyphProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).BackgroundGlyph, string.Empty, false),
        new(AppBarButton.BackgroundGlyphFontSizeProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).BackgroundGlyphFontSize, "33", false),
        new(AppBarButton.ElipseDiameterProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).ElipseDiameter, "40", false),
        new(AppBarButton.ForegroundGlyphProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).ForegroundGlyph, string.Empty, false),
        new(AppBarButton.ForegroundGlyphColorProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).ForegroundGlyphColor, null, false),
        new(AppBarButton.ForegroundGlyphFontSizeProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).ForegroundGlyphFontSize, "33", false),
        new(AppBarButton.IconProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).Icon, "Empty", false),
        new(AppBarButton.IconDataProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).IconData, null, false),
        new(AppBarButton.IconHeightProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).IconHeight, "25", false),
        new(AppBarButton.IconWidthProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).IconWidth, "25", false),
        new(AppBarButton.IsIconFilledProperty, typeof(AppBarButton), static () => new AppBarButton(), static c => ((AppBarButton)c).IsIconFilled, TextFalse, false),
        new(Arc.EndAngleProperty, typeof(Arc), static () => new Arc(), static c => ((Arc)c).EndAngle, Text0, true),
        new(Arc.StartAngleProperty, typeof(Arc), static () => new Arc(), static c => ((Arc)c).StartAngle, Text0, true),
        new(Arc.SweepDirectionProperty, typeof(Arc), static () => new Arc(), static c => ((Arc)c).SweepDirection, "Clockwise", true),
        new(Badge.AppearanceProperty, typeof(Badge), static () => new Badge(), static c => ((Badge)c).Appearance, TextPrimary, false),
        new(BBCodeBlock.CommandProperty, typeof(BBCodeBlock), static () => new BBCodeBlock(), static c => ((BBCodeBlock)c).Command, null, false),
        new(BBCodeBlock.CommandParameterProperty, typeof(BBCodeBlock), static () => new BBCodeBlock(), static c => ((BBCodeBlock)c).CommandParameter, null, false),
        new(BBCodeBlock.OpenExternalLinksProperty, typeof(BBCodeBlock), static () => new BBCodeBlock(), static c => ((BBCodeBlock)c).OpenExternalLinks, TextTrue, false),
        new(BezelButton.FocusBorderThicknessProperty, typeof(BezelButton), static () => new BezelButton(), static c => ((BezelButton)c).FocusBorderThickness, Text2222, false),
        new(BezelButton.FocusBrushProperty, typeof(BezelButton), static () => new BezelButton(), static c => ((BezelButton)c).FocusBrush, TextOrange, false),
        new(BezelButton.GlareBrushProperty, typeof(BezelButton), static () => new BezelButton(), static c => ((BezelButton)c).GlareBrush, null, false),
        new(BezelButton.GlareOpacityMaskProperty, typeof(BezelButton), static () => new BezelButton(), static c => ((BezelButton)c).GlareOpacityMask, null, false),
        new(BezelButton.InnerCornerRadiusProperty, typeof(BezelButton), static () => new BezelButton(), static c => ((BezelButton)c).InnerCornerRadius, Text2222, false),
        new(BezelButton.OuterCornerRadiusProperty, typeof(BezelButton), static () => new BezelButton(), static c => ((BezelButton)c).OuterCornerRadius, Text3333, false),
        new(BezelButton.PressedBrushProperty, typeof(BezelButton), static () => new BezelButton(), static c => ((BezelButton)c).PressedBrush, null, false),
        new(BezelRepeatButton.GlareOpacityMaskProperty, typeof(BezelRepeatButton), static () => new BezelRepeatButton(), static c => ((BezelRepeatButton)c).GlareOpacityMask, null, false),
        new(BezelRepeatButton.InnerCornerRadiusProperty, typeof(BezelRepeatButton), static () => new BezelRepeatButton(), static c => ((BezelRepeatButton)c).InnerCornerRadius, Text2222, false),
        new(BezelRepeatButton.OuterCornerRadiusProperty, typeof(BezelRepeatButton), static () => new BezelRepeatButton(), static c => ((BezelRepeatButton)c).OuterCornerRadius, Text3333, false),
        new(BezelRepeatButton.PressedBrushProperty, typeof(BezelRepeatButton), static () => new BezelRepeatButton(), static c => ((BezelRepeatButton)c).PressedBrush, "Green", false),
        new(BezelToggleButton.GlareOpacityMaskProperty, typeof(BezelToggleButton), static () => new BezelToggleButton(), static c => ((BezelToggleButton)c).GlareOpacityMask, null, false),
        new(BezelToggleButton.InnerCornerRadiusProperty, typeof(BezelToggleButton), static () => new BezelToggleButton(), static c => ((BezelToggleButton)c).InnerCornerRadius, Text2222, false),
        new(BezelToggleButton.MinorBackground1Property, typeof(BezelToggleButton), static () => new BezelToggleButton(), static c => ((BezelToggleButton)c).MinorBackground1, null, false),
        new(BezelToggleButton.OuterCornerRadiusProperty, typeof(BezelToggleButton), static () => new BezelToggleButton(), static c => ((BezelToggleButton)c).OuterCornerRadius, Text3333, false),
        new(BezelToggleButton.PressedBrushProperty, typeof(BezelToggleButton), static () => new BezelToggleButton(), static c => ((BezelToggleButton)c).PressedBrush, "Green", false),
        new(BreadcrumbBar.CommandProperty, typeof(BreadcrumbBar), static () => new BreadcrumbBar(), static c => ((BreadcrumbBar)c).Command, null, false),
        new(BreadcrumbBarItem.IconProperty, typeof(BreadcrumbBarItem), static () => new BreadcrumbBarItem(), static c => ((BreadcrumbBarItem)c).Icon, null, false),
        new(BreadcrumbBarItem.IconMarginProperty, typeof(BreadcrumbBarItem), static () => new BreadcrumbBarItem(), static c => ((BreadcrumbBarItem)c).IconMargin, Text0000, false),
        new(BreadcrumbBarItem.IsLastProperty, typeof(BreadcrumbBarItem), static () => new BreadcrumbBarItem(), static c => ((BreadcrumbBarItem)c).IsLast, TextFalse, false),
        new(BusyOverlay.IsBusyProperty, typeof(BusyOverlay), static () => new BusyOverlay(), static c => ((BusyOverlay)c).IsBusy, TextFalse, false),
        new(Button.AppearanceProperty, typeof(Button), static () => new Button(), static c => ((Button)c).Appearance, TextPrimary, false),
        new(Button.CornerRadiusProperty, typeof(Button), static () => new Button(), static c => ((Button)c).CornerRadius, Text0000, false),
        new(Button.IconProperty, typeof(Button), static () => new Button(), static c => ((Button)c).Icon, null, false),
    ];

    /// <summary>Gets the rows of group 2.</summary>
    /// <returns>Those rows.</returns>
    private static StyledPropertyRow[] Group2() =>
    [
        new(Button.MouseOverBackgroundProperty, typeof(Button), static () => new Button(), static c => ((Button)c).MouseOverBackground, null, false),
        new(Button.MouseOverBorderBrushProperty, typeof(Button), static () => new Button(), static c => ((Button)c).MouseOverBorderBrush, null, false),
        new(Button.MouseOverForegroundProperty, typeof(Button), static () => new Button(), static c => ((Button)c).MouseOverForeground, null, false),
        new(Button.PressedBackgroundProperty, typeof(Button), static () => new Button(), static c => ((Button)c).PressedBackground, null, false),
        new(Button.PressedBorderBrushProperty, typeof(Button), static () => new Button(), static c => ((Button)c).PressedBorderBrush, null, false),
        new(Button.PressedForegroundProperty, typeof(Button), static () => new Button(), static c => ((Button)c).PressedForeground, null, false),
        new(CalendarDatePicker.DateProperty, typeof(CalendarDatePicker), static () => new CalendarDatePicker(), static c => ((CalendarDatePicker)c).Date, null, false),
        new(CalendarDatePicker.FirstDayOfWeekProperty, typeof(CalendarDatePicker), static () => new CalendarDatePicker(), static c => ((CalendarDatePicker)c).FirstDayOfWeek, FirstDay, false),
        new(CalendarDatePicker.IsTodayHighlightedProperty, typeof(CalendarDatePicker), static () => new CalendarDatePicker(), static c => ((CalendarDatePicker)c).IsTodayHighlighted, TextFalse, false),
        new(Card.FooterProperty, typeof(Card), static () => new Card(), static c => ((Card)c).Footer, null, false),
        new(Card.HeaderProperty, typeof(Card), static () => new Card(), static c => ((Card)c).Header, null, false),
        new(CardAction.IconProperty, typeof(CardAction), static () => new CardAction(), static c => ((CardAction)c).Icon, null, false),
        new(CardAction.IsChevronVisibleProperty, typeof(CardAction), static () => new CardAction(), static c => ((CardAction)c).IsChevronVisible, TextTrue, false),
        new(CardColor.BrushProperty, typeof(CardColor), static () => new CardColor(), static c => ((CardColor)c).Brush, "#00000000", false),
        new(CardColor.ColorProperty, typeof(CardColor), static () => new CardColor(), static c => ((CardColor)c).Color, "#00000000", false),
        new(CardColor.SubtitleProperty, typeof(CardColor), static () => new CardColor(), static c => ((CardColor)c).Subtitle, string.Empty, false),
        new(CardColor.SubtitleFontSizeProperty, typeof(CardColor), static () => new CardColor(), static c => ((CardColor)c).SubtitleFontSize, "11", false),
        new(CardColor.TitleProperty, typeof(CardColor), static () => new CardColor(), static c => ((CardColor)c).Title, string.Empty, false),
        new(CardControl.CornerRadiusProperty, typeof(CardControl), static () => new CardControl(), static c => ((CardControl)c).CornerRadius, Text0000, false),
        new(CardControl.HeaderProperty, typeof(CardControl), static () => new CardControl(), static c => ((CardControl)c).Header, null, false),
        new(CardControl.IconProperty, typeof(CardControl), static () => new CardControl(), static c => ((CardControl)c).Icon, null, false),
        new(CardExpander.ContentPaddingProperty, typeof(CardExpander), static () => new CardExpander(), static c => ((CardExpander)c).ContentPadding, "14,16,14,16", false),
        new(CardExpander.CornerRadiusProperty, typeof(CardExpander), static () => new CardExpander(), static c => ((CardExpander)c).CornerRadius, "4,4,4,4", false),
        new(CardExpander.IconProperty, typeof(CardExpander), static () => new CardExpander(), static c => ((CardExpander)c).Icon, null, false),
        new(CheckBoxModern.BoxSizeProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).BoxSize, "40", false),
        new(CheckBoxModern.CheckBackgroundProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).CheckBackground, TextWhite, false),
        new(CheckBoxModern.CheckedSymbolProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).CheckedSymbol, "Tick", false),
        new(CheckBoxModern.DisabledStateProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).DisabledState, "Ignore", false),
        new(CheckBoxModern.DockSideProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).DockSide, "Left", false),
        new(CheckBoxModern.IsCheckedBackgroundProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).IsCheckedBackground, "LightGray", false),
        new(CheckBoxModern.RadioButtonStyleProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).RadioButtonStyle, TextFalse, false),
        new(CheckBoxModern.StrokeProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).Stroke, TextBlack, false),
        new(CheckBoxModern.StrokeThicknessProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).StrokeThickness, Text1, false),
        new(CheckBoxModern.UncheckedSymbolProperty, typeof(CheckBoxModern), static () => new CheckBoxModern(), static c => ((CheckBoxModern)c).UncheckedSymbol, "None", false),
        new(Chip.IconProperty, typeof(Chip), static () => new Chip(), static c => ((Chip)c).Icon, null, false),
        new(Chip.IsRemovableProperty, typeof(Chip), static () => new Chip(), static c => ((Chip)c).IsRemovable, TextFalse, false),
        new(Chip.IsSelectedProperty, typeof(Chip), static () => new Chip(), static c => ((Chip)c).IsSelected, TextFalse, false),
        new(Chip.RemoveCommandProperty, typeof(Chip), static () => new Chip(), static c => ((Chip)c).RemoveCommand, null, false),
        new(Chip.SelectCommandProperty, typeof(Chip), static () => new Chip(), static c => ((Chip)c).SelectCommand, null, false),
        new(Chip.TextProperty, typeof(Chip), static () => new Chip(), static c => ((Chip)c).Text, string.Empty, false),
        new(ChipGroup.RemoveChipCommandProperty, typeof(ChipGroup), static () => new ChipGroup(), static c => ((ChipGroup)c).RemoveChipCommand, null, false),
        new(ChipGroup.SelectChipCommandProperty, typeof(ChipGroup), static () => new ChipGroup(), static c => ((ChipGroup)c).SelectChipCommand, null, false),
        new(ChipGroup.SelectionModeProperty, typeof(ChipGroup), static () => new ChipGroup(), static c => ((ChipGroup)c).SelectionMode, "None", false),
        new(CircularGauge.AboveOptimalRangeColorProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).AboveOptimalRangeColor, TextTransparent, false),
        new(CircularGauge.BelowOptimalRangeColorProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).BelowOptimalRangeColor, TextTransparent, false),
        new(CircularGauge.DecimalsProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).Decimals, "2", false),
        new(CircularGauge.DialTextProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).DialText, "CrissCross", false),
        new(CircularGauge.MajorDivisionsCountProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).MajorDivisionsCount, "10", false),
        new(CircularGauge.MaxValueProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).MaxValue, "1000", false),
        new(CircularGauge.MinorDivisionsCountProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).MinorDivisionsCount, "5", false),
        new(CircularGauge.MinValueProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).MinValue, Text0, false),
        new(CircularGauge.OptimalRangeColorProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).OptimalRangeColor, TextTransparent, false),
        new(CircularGauge.OptimalRangeEndValueProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).OptimalRangeEndValue, "0.9", false),
        new(CircularGauge.OptimalRangeStartValueProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).OptimalRangeStartValue, "0.1", false),
        new(CircularGauge.PointerAngleProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).PointerAngle, "120", false),
    ];

    /// <summary>Gets the rows of group 3.</summary>
    /// <returns>Those rows.</returns>
    private static StyledPropertyRow[] Group3() =>
    [
        new(CircularGauge.PointerCapRadiusProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).PointerCapRadius, "35", false),
        new(CircularGauge.PointerColorProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).PointerColor, TextRed, false),
        new(CircularGauge.PointerLengthProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).PointerLength, "85", false),
        new(CircularGauge.RadiusProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).Radius, "150", false),
        new(CircularGauge.ScaleColorProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).ScaleColor, TextWhite, false),
        new(CircularGauge.ScaleLabelRadiusProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).ScaleLabelRadius, "90", false),
        new(CircularGauge.ScaleRadiusProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).ScaleRadius, "110", false),
        new(CircularGauge.ScaleStartAngleProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).ScaleStartAngle, "120", false),
        new(CircularGauge.ScaleSweepAngleProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).ScaleSweepAngle, "300", false),
        new(CircularGauge.ShowValueProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).ShowValue, TextTrue, false),
        new(CircularGauge.UnitProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).Unit, string.Empty, false),
        new(CircularGauge.ValueProperty, typeof(CircularGauge), static () => new CircularGauge(), static c => ((CircularGauge)c).Value, Text0, false),
        new(ColorDisplay.ColorProperty, typeof(ColorDisplay), static () => new ColorDisplay(), static c => ((ColorDisplay)c).Color, TextTransparent, false),
        new(ColorDisplay.CornerRadiusProperty, typeof(ColorDisplay), static () => new ColorDisplay(), static c => ((ColorDisplay)c).CornerRadius, "0,0,0,0", false),
        new(ColorDisplay.SecondColorProperty, typeof(ColorDisplay), static () => new ColorDisplay(), static c => ((ColorDisplay)c).SecondColor, null, false),
        new(ColorDisplay.ShowSecondColorProperty, typeof(ColorDisplay), static () => new ColorDisplay(), static c => ((ColorDisplay)c).ShowSecondColor, TextFalse, false),
        new(ComboBox.CornerRadiusProperty, typeof(ComboBox), static () => new ComboBox(), static c => ((ComboBox)c).CornerRadius, Text0000, false),
        new(CommandButton.ErrorContentProperty, typeof(CommandButton), static () => new CommandButton(), static c => ((CommandButton)c).ErrorContent, null, false),
        new(CommandButton.ExecutingContentProperty, typeof(CommandButton), static () => new CommandButton(), static c => ((CommandButton)c).ExecutingContent, "Working...", false),
        new(CommandButton.ProgressProperty, typeof(CommandButton), static () => new CommandButton(), static c => ((CommandButton)c).Progress, null, false),
        new(CommandButton.StateProperty, typeof(CommandButton), static () => new CommandButton(), static c => ((CommandButton)c).State, "Idle", false),
        new(ContentDialog.CloseButtonAppearanceProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).CloseButtonAppearance, TextSecondary, false),
        new(ContentDialog.CloseButtonCommandProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).CloseButtonCommand, null, false),
        new(ContentDialog.CloseButtonTextProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).CloseButtonText, "Close", false),
        new(ContentDialog.DefaultButtonProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).DefaultButton, TextPrimary, false),
        new(ContentDialog.DialogHeightProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).DialogHeight, TextInfinity, false),
        new(ContentDialog.DialogMarginProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).DialogMargin, Text0000, false),
        new(ContentDialog.DialogMaxHeightProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).DialogMaxHeight, TextInfinity, false),
        new(ContentDialog.DialogMaxWidthProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).DialogMaxWidth, TextInfinity, false),
        new(ContentDialog.DialogWidthProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).DialogWidth, TextInfinity, false),
        new(ContentDialog.IsFooterVisibleProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).IsFooterVisible, TextTrue, false),
        new(ContentDialog.IsPrimaryButtonEnabledProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).IsPrimaryButtonEnabled, TextTrue, false),
        new(ContentDialog.IsSecondaryButtonEnabledProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).IsSecondaryButtonEnabled, TextTrue, false),
        new(ContentDialog.PrimaryButtonAppearanceProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).PrimaryButtonAppearance, TextPrimary, false),
        new(ContentDialog.PrimaryButtonCommandProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).PrimaryButtonCommand, null, false),
        new(ContentDialog.PrimaryButtonTextProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).PrimaryButtonText, string.Empty, false),
        new(ContentDialog.SecondaryButtonAppearanceProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).SecondaryButtonAppearance, TextSecondary, false),
        new(ContentDialog.SecondaryButtonCommandProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).SecondaryButtonCommand, null, false),
        new(ContentDialog.SecondaryButtonTextProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).SecondaryButtonText, string.Empty, false),
        new(ContentDialog.TitleProperty, typeof(ContentDialog), static () => new ContentDialog(), static c => ((ContentDialog)c).Title, null, false),
        new(DataFilterPanel.AddFilterCommandProperty, typeof(DataFilterPanel), static () => new DataFilterPanel(), static c => ((DataFilterPanel)c).AddFilterCommand, null, false),
        new(DataFilterPanel.ApplyFiltersCommandProperty, typeof(DataFilterPanel), static () => new DataFilterPanel(), static c => ((DataFilterPanel)c).ApplyFiltersCommand, null, false),
        new(DataFilterPanel.ClearFiltersCommandProperty, typeof(DataFilterPanel), static () => new DataFilterPanel(), static c => ((DataFilterPanel)c).ClearFiltersCommand, null, false),
        new(DataFilterPanel.RemoveFilterCommandProperty, typeof(DataFilterPanel), static () => new DataFilterPanel(), static c => ((DataFilterPanel)c).RemoveFilterCommand, null, false),
        new(DataFilterPanel.ResultCountProperty, typeof(DataFilterPanel), static () => new DataFilterPanel(), static c => ((DataFilterPanel)c).ResultCount, null, false),
        new(DataFilterPanel.SearchTextProperty, typeof(DataFilterPanel), static () => new DataFilterPanel(), static c => ((DataFilterPanel)c).SearchText, null, false),
        new(DataGrid.CheckBoxColumnEditingElementStyleProperty, typeof(DataGrid), static () => new DataGrid(), static c => ((DataGrid)c).CheckBoxColumnEditingElementStyle, null, false),
        new(DataGrid.CheckBoxColumnElementStyleProperty, typeof(DataGrid), static () => new DataGrid(), static c => ((DataGrid)c).CheckBoxColumnElementStyle, null, false),
        new(DataPager.PageRequestCommandProperty, typeof(DataPager), static () => new DataPager(), static c => ((DataPager)c).PageRequestCommand, null, false),
        new(DataPager.SortDescendingProperty, typeof(DataPager), static () => new DataPager(), static c => ((DataPager)c).SortDescending, TextFalse, false),
        new(DataPager.SortKeyProperty, typeof(DataPager), static () => new DataPager(), static c => ((DataPager)c).SortKey, null, false),
    ];

    /// <summary>Gets the rows of group 4.</summary>
    /// <returns>Those rows.</returns>
    private static StyledPropertyRow[] Group4() =>
    [
        new(
            DateTimeRangePicker.RangeChangedCommandProperty,
            typeof(DateTimeRangePicker),
            static () => new DateTimeRangePicker(),
            static c => ((DateTimeRangePicker)c).RangeChangedCommand,
            null,
            false),
        new(DateTimeRangePicker.RangeLabelProperty, typeof(DateTimeRangePicker), static () => new DateTimeRangePicker(), static c => ((DateTimeRangePicker)c).RangeLabel, null, false),
        new(
            DateTimeRangePicker.ReferenceTimeProperty,
            typeof(DateTimeRangePicker),
            static () => new DateTimeRangePicker(),
            static c => ((DateTimeRangePicker)c).ReferenceTime,
            "01/01/0001 00:00:00 +00:00",
            false),
        new(DateTimeRangePicker.SelectedPresetProperty, typeof(DateTimeRangePicker), static () => new DateTimeRangePicker(), static c => ((DateTimeRangePicker)c).SelectedPreset, "Custom", false),
        new(Expander.CornerRadiusProperty, typeof(global::Avalonia.Controls.Border), static () => new Expander(), static c => ((Expander)c).CornerRadius, Text0000, false),
        new(FilterBar.ClearAllCommandProperty, typeof(FilterBar), static () => new FilterBar(), static c => ((FilterBar)c).ClearAllCommand, null, false),
        new(FilterBar.RemoveFilterCommandProperty, typeof(FilterBar), static () => new FilterBar(), static c => ((FilterBar)c).RemoveFilterCommand, null, false),
        new(
            FluentNavigationWindow.NavigationViewProperty,
            typeof(FluentNavigationWindow),
            static () => new FluentNavigationWindow(),
            static c => ((FluentNavigationWindow)c).NavigationView,
            null,
            false),
        new(FontIcon.FontFamilyProperty, typeof(FontIcon), static () => new FontIcon(), static c => ((FontIcon)c).FontFamily, "$Default", false),
        new(FontIcon.FontSizeProperty, typeof(FontIcon), static () => new FontIcon(), static c => ((FontIcon)c).FontSize, "20", false),
        new(FontIcon.FontStyleProperty, typeof(FontIcon), static () => new FontIcon(), static c => ((FontIcon)c).FontStyle, TextNormal, false),
        new(FontIcon.FontWeightProperty, typeof(FontIcon), static () => new FontIcon(), static c => ((FontIcon)c).FontWeight, TextNormal, false),
        new(FontIcon.GlyphProperty, typeof(FontIcon), static () => new FontIcon(), static c => ((FontIcon)c).Glyph, string.Empty, false),
        new(
            FormattedTextPresenter.DefaultFontSizeProperty,
            typeof(FormattedTextPresenter),
            static () => new FormattedTextPresenter(),
            static c => ((FormattedTextPresenter)c).DefaultFontSize,
            "14",
            true),
        new(
            FormattedTextPresenter.DefaultForegroundProperty,
            typeof(FormattedTextPresenter),
            static () => new FormattedTextPresenter(),
            static c => ((FormattedTextPresenter)c).DefaultForeground,
            null,
            true),
        new(Gauges.ValueProperty, typeof(Gauges), static () => new Gauges(), static c => ((Gauges)c).Value, Text0, false),
        new(GelButton.FocusBorderThicknessProperty, typeof(GelButton), static () => new GelButton(), static c => ((GelButton)c).FocusBorderThickness, Text2222, false),
        new(GelButton.FocusBrushProperty, typeof(GelButton), static () => new GelButton(), static c => ((GelButton)c).FocusBrush, TextOrange, false),
        new(GelButton.GlareBrushProperty, typeof(GelButton), static () => new GelButton(), static c => ((GelButton)c).GlareBrush, null, false),
        new(GelButton.InnerCornerRadiusProperty, typeof(GelButton), static () => new GelButton(), static c => ((GelButton)c).InnerCornerRadius, Text2222, false),
        new(GelButton.OuterCornerRadiusProperty, typeof(GelButton), static () => new GelButton(), static c => ((GelButton)c).OuterCornerRadius, Text3333, false),
        new(GelRepeatButton.FocusBorderThicknessProperty, typeof(GelRepeatButton), static () => new GelRepeatButton(), static c => ((GelRepeatButton)c).FocusBorderThickness, Text2222, false),
        new(GelRepeatButton.FocusBrushProperty, typeof(GelRepeatButton), static () => new GelRepeatButton(), static c => ((GelRepeatButton)c).FocusBrush, TextOrange, false),
        new(GelRepeatButton.GlareBrushProperty, typeof(GelRepeatButton), static () => new GelRepeatButton(), static c => ((GelRepeatButton)c).GlareBrush, null, false),
        new(GelRepeatButton.InnerCornerRadiusProperty, typeof(GelRepeatButton), static () => new GelRepeatButton(), static c => ((GelRepeatButton)c).InnerCornerRadius, "48,48,48,48", false),
    ];

    /// <summary>Gets the rows of group 5.</summary>
    /// <returns>Those rows.</returns>
    private static StyledPropertyRow[] Group5() =>
    [
        new(GelRepeatButton.OuterCornerRadiusProperty, typeof(GelRepeatButton), static () => new GelRepeatButton(), static c => ((GelRepeatButton)c).OuterCornerRadius, "50,50,50,50", false),
        new(GelToggleButton.FocusBorderThicknessProperty, typeof(GelToggleButton), static () => new GelToggleButton(), static c => ((GelToggleButton)c).FocusBorderThickness, Text2222, false),
        new(GelToggleButton.FocusBrushProperty, typeof(GelToggleButton), static () => new GelToggleButton(), static c => ((GelToggleButton)c).FocusBrush, TextOrange, false),
        new(GelToggleButton.GlareBrushProperty, typeof(GelToggleButton), static () => new GelToggleButton(), static c => ((GelToggleButton)c).GlareBrush, null, false),
        new(GelToggleButton.InnerCornerRadiusProperty, typeof(GelToggleButton), static () => new GelToggleButton(), static c => ((GelToggleButton)c).InnerCornerRadius, "48,48,48,48", false),
        new(GelToggleButton.OuterCornerRadiusProperty, typeof(GelToggleButton), static () => new GelToggleButton(), static c => ((GelToggleButton)c).OuterCornerRadius, "50,50,50,50", false),
        new(GifImage.AnimationSpeedRatioProperty, typeof(GifImage), static () => new GifImage(), static c => ((GifImage)c).AnimationSpeedRatio, null, false),
        new(GifImage.AutoStartProperty, typeof(GifImage), static () => new GifImage(), static c => ((GifImage)c).AutoStart, TextTrue, false),
        new(GifImage.CornerRadiusProperty, typeof(GifImage), static () => new GifImage(), static c => ((GifImage)c).CornerRadius, Text0000, false),
        new(GifImage.CurrentFrameIndexProperty, typeof(GifImage), static () => new GifImage(), static c => ((GifImage)c).CurrentFrameIndex, Text0, false),
        new(GifImage.IsAnimatingProperty, typeof(GifImage), static () => new GifImage(), static c => ((GifImage)c).IsAnimating, TextFalse, false),
        new(GifImage.RepeatCountProperty, typeof(GifImage), static () => new GifImage(), static c => ((GifImage)c).RepeatCount, Text0, false),
        new(GifImage.SourceUriProperty, typeof(GifImage), static () => new GifImage(), static c => ((GifImage)c).SourceUri, null, false),
        new(GifImage.StretchDirectionProperty, typeof(global::Avalonia.Controls.Image), static () => new GifImage(), static c => ((GifImage)c).StretchDirection, "Both", true),
        new(HexColorTextBox.ColorProperty, typeof(HexColorTextBox), static () => new HexColorTextBox(), static c => ((HexColorTextBox)c).Color, TextRed, false),
        new(HueSlider.SelectedColorProperty, typeof(HueSlider), static () => new HueSlider(), static c => ((HueSlider)c).SelectedColor, TextRed, false),
        new(HueSlider.SelectedHueProperty, typeof(HueSlider), static () => new HueSlider(), static c => ((HueSlider)c).SelectedHue, Text0, false),
        new(HyperlinkButton.NavigateUriProperty, typeof(HyperlinkButton), static () => new HyperlinkButton(), static c => ((HyperlinkButton)c).NavigateUri, string.Empty, false),
        new(IconElement.ForegroundProperty, typeof(global::Avalonia.Controls.Documents.TextElement), static () => new IconElement(), static c => ((IconElement)c).Foreground, TextBlack, false),
        new(Image.CornerRadiusProperty, typeof(Image), static () => new Image(), static c => ((Image)c).CornerRadius, Text0000, false),
        new(InfoBadge.CornerRadiusProperty, typeof(InfoBadge), static () => new InfoBadge(), static c => ((InfoBadge)c).CornerRadius, "8,8,8,8", false),
        new(InfoBadge.IconProperty, typeof(InfoBadge), static () => new InfoBadge(), static c => ((InfoBadge)c).Icon, null, false),
        new(InfoBadge.SeverityProperty, typeof(InfoBadge), static () => new InfoBadge(), static c => ((InfoBadge)c).Severity, "Informational", false),
        new(InfoBadge.ValueProperty, typeof(InfoBadge), static () => new InfoBadge(), static c => ((InfoBadge)c).Value, string.Empty, false),
        new(InfoBar.IsClosableProperty, typeof(InfoBar), static () => new InfoBar(), static c => ((InfoBar)c).IsClosable, TextTrue, false),
        new(InfoBar.IsIconVisibleProperty, typeof(InfoBar), static () => new InfoBar(), static c => ((InfoBar)c).IsIconVisible, TextTrue, false),
        new(InfoBar.IsOpenProperty, typeof(InfoBar), static () => new InfoBar(), static c => ((InfoBar)c).IsOpen, TextFalse, false),
        new(InfoBar.MessageProperty, typeof(InfoBar), static () => new InfoBar(), static c => ((InfoBar)c).Message, string.Empty, false),
        new(InfoBar.SeverityProperty, typeof(InfoBar), static () => new InfoBar(), static c => ((InfoBar)c).Severity, "Informational", false),
        new(InfoBar.TitleProperty, typeof(InfoBar), static () => new InfoBar(), static c => ((InfoBar)c).Title, string.Empty, false),
        new(ListView.ViewStateProperty, typeof(ListView), static () => new ListView(), static c => ((ListView)c).ViewState, "Default", false),
        new(LoadingScreen.IsLoadingProperty, typeof(LoadingScreen), static () => new LoadingScreen(), static c => ((LoadingScreen)c).IsLoading, TextFalse, false),
        new(MenuItem.IconProperty, typeof(global::Avalonia.Controls.MenuItem), static () => new MenuItem(), static c => ((MenuItem)c).Icon, null, false),
        new(MessageBox.CloseButtonTextProperty, typeof(MessageBox), static () => new MessageBox(), static c => ((MessageBox)c).CloseButtonText, "Close", false),
        new(MessageBox.IsPrimaryButtonEnabledProperty, typeof(MessageBox), static () => new MessageBox(), static c => ((MessageBox)c).IsPrimaryButtonEnabled, TextTrue, false),
        new(MessageBox.IsSecondaryButtonEnabledProperty, typeof(MessageBox), static () => new MessageBox(), static c => ((MessageBox)c).IsSecondaryButtonEnabled, TextTrue, false),
        new(MessageBox.PrimaryButtonTextProperty, typeof(MessageBox), static () => new MessageBox(), static c => ((MessageBox)c).PrimaryButtonText, string.Empty, false),
        new(MessageBox.SecondaryButtonTextProperty, typeof(MessageBox), static () => new MessageBox(), static c => ((MessageBox)c).SecondaryButtonText, string.Empty, false),
        new(MessageBox.ShowTitleProperty, typeof(MessageBox), static () => new MessageBox(), static c => ((MessageBox)c).ShowTitle, TextTrue, false),
        new(NavigationControls.CanGoBackProperty, typeof(NavigationControls), static () => new NavigationControls(), static c => ((NavigationControls)c).CanGoBack, TextFalse, false),
        new(NavigationControls.CanGoForwardProperty, typeof(NavigationControls), static () => new NavigationControls(), static c => ((NavigationControls)c).CanGoForward, TextFalse, false),
        new(NavigationViewItem.IconProperty, typeof(NavigationViewItem), static () => new NavigationViewItem(), static c => ((NavigationViewItem)c).Icon, null, false),
        new(NavigationViewItem.InfoBadgeProperty, typeof(NavigationViewItem), static () => new NavigationViewItem(), static c => ((NavigationViewItem)c).InfoBadge, null, false),
        new(NavigationViewItem.IsActiveProperty, typeof(NavigationViewItem), static () => new NavigationViewItem(), static c => ((NavigationViewItem)c).IsActive, TextFalse, false),
        new(NavigationViewItem.IsExpandedProperty, typeof(NavigationViewItem), static () => new NavigationViewItem(), static c => ((NavigationViewItem)c).IsExpanded, TextFalse, false),
        new(NavigationViewItem.IsPaneOpenProperty, typeof(NavigationViewItem), static () => new NavigationViewItem(), static c => ((NavigationViewItem)c).IsPaneOpen, TextFalse, false),
        new(NavigationViewItem.MenuItemsSourceProperty, typeof(NavigationViewItem), static () => new NavigationViewItem(), static c => ((NavigationViewItem)c).MenuItemsSource, null, false),
        new(
            NavigationViewItem.NavigationCacheModeProperty,
            typeof(NavigationViewItem),
            static () => new NavigationViewItem(),
            static c => ((NavigationViewItem)c).NavigationCacheMode,
            "Disabled",
            false),
        new(NavigationViewItem.TargetHostNameProperty, typeof(NavigationViewItem), static () => new NavigationViewItem(), static c => ((NavigationViewItem)c).TargetHostName, string.Empty, false),
    ];

    /// <summary>Gets the rows of group 6.</summary>
    /// <returns>Those rows.</returns>
    private static StyledPropertyRow[] Group6() =>
    [
        new(NavigationViewItem.TargetPageTagProperty, typeof(NavigationViewItem), static () => new NavigationViewItem(), static c => ((NavigationViewItem)c).TargetPageTag, string.Empty, false),
        new(NavigationViewItemHeader.IconProperty, typeof(NavigationViewItemHeader), static () => new NavigationViewItemHeader(), static c => ((NavigationViewItemHeader)c).Icon, null, false),
        new(NavigationViewItemHeader.TextProperty, typeof(NavigationViewItemHeader), static () => new NavigationViewItemHeader(), static c => ((NavigationViewItemHeader)c).Text, string.Empty, false),
        new(
            NavigationViewItemSeparator.OrientationProperty,
            typeof(NavigationViewItemSeparator),
            static () => new NavigationViewItemSeparator(),
            static c => ((NavigationViewItemSeparator)c).Orientation,
            "Horizontal",
            false),
        new(NumberBox.CornerRadiusProperty, typeof(NumberBox), static () => new NumberBox(), static c => ((NumberBox)c).CornerRadius, Text0000, false),
        new(NumericPushButton.NumericValueProperty, typeof(NumericPushButton), static () => new NumericPushButton(), static c => ((NumericPushButton)c).NumericValue, Text0, false),
        new(PagedDocumentPresenter.CaretBrushProperty, typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter(), static c => ((PagedDocumentPresenter)c).CaretBrush, null, true),
        new(PagedDocumentPresenter.CaretIndexProperty, typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter(), static c => ((PagedDocumentPresenter)c).CaretIndex, Text0, true),
        new(
            PagedDocumentPresenter.DefaultFontFamilyProperty,
            typeof(PagedDocumentPresenter),
            static () => new PagedDocumentPresenter(),
            static c => ((PagedDocumentPresenter)c).DefaultFontFamily,
            "$Default",
            true),
        new(
            PagedDocumentPresenter.DefaultForegroundProperty,
            typeof(PagedDocumentPresenter),
            static () => new PagedDocumentPresenter(),
            static c => ((PagedDocumentPresenter)c).DefaultForeground,
            TextBlack,
            true),
        new(PagedDocumentPresenter.DocumentProperty, typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter(), static c => ((PagedDocumentPresenter)c).Document, null, true),
        new(
            PagedDocumentPresenter.SelectionBrushProperty,
            typeof(PagedDocumentPresenter),
            static () => new PagedDocumentPresenter(),
            static c => ((PagedDocumentPresenter)c).SelectionBrush,
            "#50286edc",
            true),
        new(PagedDocumentPresenter.SelectionEndProperty, typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter(), static c => ((PagedDocumentPresenter)c).SelectionEnd, Text0, true),
        new(
            PagedDocumentPresenter.SelectionStartProperty,
            typeof(PagedDocumentPresenter),
            static () => new PagedDocumentPresenter(),
            static c => ((PagedDocumentPresenter)c).SelectionStart,
            Text0,
            true),
        new(PagedDocumentPresenter.ShowCaretProperty, typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter(), static c => ((PagedDocumentPresenter)c).ShowCaret, TextFalse, true),
        new(PathIcon.DataProperty, typeof(PathIcon), static () => new PathIcon(), static c => ((PathIcon)c).Data, null, true),
        new(PersonPicture.BadgeGlyphProperty, typeof(PersonPicture), static () => new PersonPicture(), static c => ((PersonPicture)c).BadgeGlyph, string.Empty, false),
        new(PersonPicture.BadgeNumberProperty, typeof(PersonPicture), static () => new PersonPicture(), static c => ((PersonPicture)c).BadgeNumber, Text0, false),
        new(PersonPicture.BadgeTextProperty, typeof(PersonPicture), static () => new PersonPicture(), static c => ((PersonPicture)c).BadgeText, string.Empty, false),
        new(PersonPicture.DisplayNameProperty, typeof(PersonPicture), static () => new PersonPicture(), static c => ((PersonPicture)c).DisplayName, string.Empty, false),
        new(PersonPicture.InitialsProperty, typeof(PersonPicture), static () => new PersonPicture(), static c => ((PersonPicture)c).Initials, string.Empty, false),
        new(PersonPicture.IsGroupProperty, typeof(PersonPicture), static () => new PersonPicture(), static c => ((PersonPicture)c).IsGroup, TextFalse, false),
        new(ProgressBar.CornerRadiusProperty, typeof(ProgressBar), static () => new ProgressBar(), static c => ((ProgressBar)c).CornerRadius, Text0000, false),
        new(ProgressRing.CoverRingStrokeProperty, typeof(ProgressRing), static () => new ProgressRing(), static c => ((ProgressRing)c).CoverRingStroke, TextBlack, false),
        new(ProgressRing.CoverRingVisibilityProperty, typeof(ProgressRing), static () => new ProgressRing(), static c => ((ProgressRing)c).CoverRingVisibility, TextTrue, false),
    ];

    /// <summary>Gets the rows of group 7.</summary>
    /// <returns>Those rows.</returns>
    private static StyledPropertyRow[] Group7() =>
    [
        new(ProgressRing.EngAngleProperty, typeof(ProgressRing), static () => new ProgressRing(), static c => ((ProgressRing)c).EngAngle, "180", false),
        new(ProgressRing.IndeterminateAngleProperty, typeof(ProgressRing), static () => new ProgressRing(), static c => ((ProgressRing)c).IndeterminateAngle, "180", false),
        new(ProgressRing.IsActiveProperty, typeof(ProgressRing), static () => new ProgressRing(), static c => ((ProgressRing)c).IsActive, TextFalse, false),
        new(ProgressRing.IsIndeterminateProperty, typeof(ProgressRing), static () => new ProgressRing(), static c => ((ProgressRing)c).IsIndeterminate, TextFalse, false),
        new(ProgressRing.ProgressProperty, typeof(ProgressRing), static () => new ProgressRing(), static c => ((ProgressRing)c).Progress, "50", false),
        new(PropertyGridLite.CommitChangesCommandProperty, typeof(PropertyGridLite), static () => new PropertyGridLite(), static c => ((PropertyGridLite)c).CommitChangesCommand, null, false),
        new(PropertyGridLite.ResetChangesCommandProperty, typeof(PropertyGridLite), static () => new PropertyGridLite(), static c => ((PropertyGridLite)c).ResetChangesCommand, null, false),
        new(PropertyGridLite.SearchTextProperty, typeof(PropertyGridLite), static () => new PropertyGridLite(), static c => ((PropertyGridLite)c).SearchText, null, false),
        new(ReactiveFormField.FieldKeyProperty, typeof(ReactiveFormField), static () => new ReactiveFormField(), static c => ((ReactiveFormField)c).FieldKey, null, false),
        new(ReactiveFormField.HeaderProperty, typeof(ReactiveFormField), static () => new ReactiveFormField(), static c => ((ReactiveFormField)c).Header, null, false),
        new(ReactiveFormField.HelperTextProperty, typeof(ReactiveFormField), static () => new ReactiveFormField(), static c => ((ReactiveFormField)c).HelperText, null, false),
        new(ReactiveFormField.IsRequiredProperty, typeof(ReactiveFormField), static () => new ReactiveFormField(), static c => ((ReactiveFormField)c).IsRequired, TextFalse, false),
        new(ReactiveFormField.StateProperty, typeof(ReactiveFormField), static () => new ReactiveFormField(), static c => ((ReactiveFormField)c).State, TextNormal, false),
        new(RichTextBox.AcceptsReturnProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).AcceptsReturn, TextTrue, false),
        new(RichTextBox.AcceptsTabProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).AcceptsTab, TextTrue, false),
        new(RichTextBox.CaretBrushProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).CaretBrush, TextWhite, false),
        new(RichTextBox.EditModeProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).EditMode, "EditOnFocus", false),
        new(RichTextBox.HorizontalScrollBarVisibilityProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).HorizontalScrollBarVisibility, "Disabled", false),
        new(RichTextBox.IsDocumentEnabledProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).IsDocumentEnabled, TextFalse, false),
        new(RichTextBox.IsDragDropEnabledProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).IsDragDropEnabled, TextTrue, false),
        new(RichTextBox.IsFormattingEnabledProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).IsFormattingEnabled, TextTrue, false),
        new(RichTextBox.IsImageDropEnabledProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).IsImageDropEnabled, TextTrue, false),
        new(RichTextBox.IsImagePasteEnabledProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).IsImagePasteEnabled, TextTrue, false),
        new(RichTextBox.IsPageLayoutEnabledProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).IsPageLayoutEnabled, TextFalse, false),
        new(RichTextBox.IsRichClipboardEnabledProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).IsRichClipboardEnabled, TextTrue, false),
        new(RichTextBox.IsTextSelectionEnabledProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).IsTextSelectionEnabled, TextFalse, false),
        new(RichTextBox.MaxDroppedTextFileBytesProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).MaxDroppedTextFileBytes, "1048576", false),
        new(RichTextBox.RevisionAuthorProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).RevisionAuthor, string.Empty, false),
        new(RichTextBox.SelectionBrushProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).SelectionBrush, "#400078d4", false),
        new(RichTextBox.TextProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).Text, string.Empty, false),
        new(RichTextBox.TextWrappingProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).TextWrapping, "Wrap", false),
        new(RichTextBox.TrackChangesProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).TrackChanges, TextFalse, false),
        new(RichTextBox.VerticalScrollBarVisibilityProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).VerticalScrollBarVisibility, "Auto", false),
        new(RichTextBox.WatermarkProperty, typeof(RichTextBox), static () => new RichTextBox(), static c => ((RichTextBox)c).Watermark, null, false),
        new(RichTextEditorRibbon.EditorProperty, typeof(RichTextEditorRibbon), static () => new RichTextEditorRibbon(), static c => ((RichTextEditorRibbon)c).Editor, null, false),
        new(SearchBox.ClearCommandProperty, typeof(SearchBox), static () => new SearchBox(), static c => ((SearchBox)c).ClearCommand, null, false),
        new(SearchBox.PlaceholderTextProperty, typeof(SearchBox), static () => new SearchBox(), static c => ((SearchBox)c).PlaceholderText, "Search", false),
        new(SearchBox.SearchCommandProperty, typeof(SearchBox), static () => new SearchBox(), static c => ((SearchBox)c).SearchCommand, null, false),
        new(SearchBox.TextProperty, typeof(SearchBox), static () => new SearchBox(), static c => ((SearchBox)c).Text, string.Empty, false),
        new(SegmentedControl.SelectionChangedCommandProperty, typeof(SegmentedControl), static () => new SegmentedControl(), static c => ((SegmentedControl)c).SelectionChangedCommand, null, false),
        new(Snackbar.AppearanceProperty, typeof(Snackbar), static () => new Snackbar(), static c => ((Snackbar)c).Appearance, TextSecondary, false),
        new(Snackbar.ContentForegroundProperty, typeof(Snackbar), static () => new Snackbar(), static c => ((Snackbar)c).ContentForeground, null, false),
        new(Snackbar.IconProperty, typeof(Snackbar), static () => new Snackbar(), static c => ((Snackbar)c).Icon, null, false),
        new(Snackbar.IsCloseButtonEnabledProperty, typeof(Snackbar), static () => new Snackbar(), static c => ((Snackbar)c).IsCloseButtonEnabled, TextTrue, false),
        new(Snackbar.IsShownProperty, typeof(Snackbar), static () => new Snackbar(), static c => ((Snackbar)c).IsShown, TextFalse, false),
        new(Snackbar.TimeoutProperty, typeof(Snackbar), static () => new Snackbar(), static c => ((Snackbar)c).Timeout, "00:00:02", false),
        new(Snackbar.TitleProperty, typeof(Snackbar), static () => new Snackbar(), static c => ((Snackbar)c).Title, null, false),
        new(Stepper.CancelCommandProperty, typeof(Stepper), static () => new Stepper(), static c => ((Stepper)c).CancelCommand, null, false),
        new(Stepper.CurrentKeyProperty, typeof(Stepper), static () => new Stepper(), static c => ((Stepper)c).CurrentKey, null, false),
        new(Stepper.FinishCommandProperty, typeof(Stepper), static () => new Stepper(), static c => ((Stepper)c).FinishCommand, null, false),
        new(Stepper.StepRequestedCommandProperty, typeof(Stepper), static () => new Stepper(), static c => ((Stepper)c).StepRequestedCommand, null, false),
        new(SymbolIcon.FilledProperty, typeof(SymbolIcon), static () => new SymbolIcon(), static c => ((SymbolIcon)c).Filled, TextFalse, false),
        new(SymbolIcon.SymbolProperty, typeof(SymbolIcon), static () => new SymbolIcon(), static c => ((SymbolIcon)c).Symbol, "Empty", false),
        new(TextBlock.AppearanceProperty, typeof(TextBlock), static () => new TextBlock(), static c => ((TextBlock)c).Appearance, TextPrimary, false),
        new(TextBlock.FontTypographyProperty, typeof(TextBlock), static () => new TextBlock(), static c => ((TextBlock)c).FontTypography, "Body", false),
    ];

    /// <summary>Gets the rows of group 8.</summary>
    /// <returns>Those rows.</returns>
    private static StyledPropertyRow[] Group8() =>
    [
        new(TextBox.ClearButtonEnabledProperty, typeof(TextBox), static () => new TextBox(), static c => ((TextBox)c).ClearButtonEnabled, TextTrue, false),
        new(TextBox.IconProperty, typeof(TextBox), static () => new TextBox(), static c => ((TextBox)c).Icon, null, false),
        new(TextBox.IconPlacementProperty, typeof(TextBox), static () => new TextBox(), static c => ((TextBox)c).IconPlacement, "Left", false),
        new(TextBox.IsTextSelectionEnabledProperty, typeof(TextBox), static () => new TextBox(), static c => ((TextBox)c).IsTextSelectionEnabled, TextFalse, false),
        new(TextBox.PlaceholderEnabledProperty, typeof(TextBox), static () => new TextBox(), static c => ((TextBox)c).PlaceholderEnabled, TextTrue, false),
        new(TextBox.PlaceholderTextProperty, typeof(global::Avalonia.Controls.TextBox), static () => new TextBox(), static c => ((TextBox)c).PlaceholderText, string.Empty, false),
        new(ThemeSwitcher.ThemeChangedCommandProperty, typeof(ThemeSwitcher), static () => new ThemeSwitcher(), static c => ((ThemeSwitcher)c).ThemeChangedCommand, null, false),
        new(ThumbRate.SelectedBrushProperty, typeof(ThumbRate), static () => new ThumbRate(), static c => ((ThumbRate)c).SelectedBrush, "DodgerBlue", false),
        new(ThumbRate.ThumbDownCommandProperty, typeof(ThumbRate), static () => new ThumbRate(), static c => ((ThumbRate)c).ThumbDownCommand, null, false),
        new(ThumbRate.ThumbSizeProperty, typeof(ThumbRate), static () => new ThumbRate(), static c => ((ThumbRate)c).ThumbSize, "24", false),
        new(ThumbRate.ThumbUpCommandProperty, typeof(ThumbRate), static () => new ThumbRate(), static c => ((ThumbRate)c).ThumbUpCommand, null, false),
        new(ThumbRate.UnselectedBrushProperty, typeof(ThumbRate), static () => new ThumbRate(), static c => ((ThumbRate)c).UnselectedBrush, "Gray", false),
        new(TimePicker.ClockIdentifierProperty, typeof(TimePicker), static () => new TimePicker(), static c => ((TimePicker)c).ClockIdentifier, "Clock24Hour", false),
        new(TimePicker.HeaderProperty, typeof(TimePicker), static () => new TimePicker(), static c => ((TimePicker)c).Header, null, false),
        new(TimePicker.TimeProperty, typeof(TimePicker), static () => new TimePicker(), static c => ((TimePicker)c).Time, "00:00:00", false),
        new(TitleBar.ButtonsBackgroundProperty, typeof(TitleBar), static () => new TitleBar(), static c => ((TitleBar)c).ButtonsBackground, TextWhite, false),
        new(TitleBar.ButtonsForegroundProperty, typeof(TitleBar), static () => new TitleBar(), static c => ((TitleBar)c).ButtonsForeground, TextBlack, false),
        new(TitleBar.HeaderProperty, typeof(TitleBar), static () => new TitleBar(), static c => ((TitleBar)c).Header, null, false),
        new(TitleBar.IconProperty, typeof(TitleBar), static () => new TitleBar(), static c => ((TitleBar)c).Icon, null, false),
        new(TitleBar.IsMaximizedProperty, typeof(TitleBar), static () => new TitleBar(), static c => ((TitleBar)c).IsMaximized, TextFalse, false),
        new(TitleBar.ShowCloseProperty, typeof(TitleBar), static () => new TitleBar(), static c => ((TitleBar)c).ShowClose, TextTrue, false),
        new(TitleBar.ShowMaximizeProperty, typeof(TitleBar), static () => new TitleBar(), static c => ((TitleBar)c).ShowMaximize, TextTrue, false),
        new(TitleBar.ShowMinimizeProperty, typeof(TitleBar), static () => new TitleBar(), static c => ((TitleBar)c).ShowMinimize, TextTrue, false),
        new(TitleBar.TitleProperty, typeof(TitleBar), static () => new TitleBar(), static c => ((TitleBar)c).Title, null, false),
        new(ToggleButton.ChevronSizeProperty, typeof(ToggleButton), static () => new ToggleButton(), static c => ((ToggleButton)c).ChevronSize, "10", false),
        new(ValidationSummary.NavigateToFieldCommandProperty, typeof(ValidationSummary), static () => new ValidationSummary(), static c => ((ValidationSummary)c).NavigateToFieldCommand, null, false),
        new(VirtualizingGridView.OrientationProperty, typeof(VirtualizingGridView), static () => new VirtualizingGridView(), static c => ((VirtualizingGridView)c).Orientation, "Vertical", false),
        new(
            VirtualizingItemsControl.CacheLengthUnitProperty,
            typeof(VirtualizingItemsControl),
            static () => new VirtualizingItemsControl(),
            static c => ((VirtualizingItemsControl)c).CacheLengthUnit,
            TextFalse,
            true),
    ];
}
