// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using NavigationUserControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Size = Avalonia.Size;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the control registration tests share.</summary>
internal static class ControlRegistrationPropertyFixtures
{
    /// <summary>The number of rows each property samples.</summary>
    internal const int Samples = 1000;

    /// <summary>The default side of a number pad button.</summary>
    internal const double ButtonSide = 48;

    /// <summary>The default gap between buttons and between stars.</summary>
    internal const double Gap = 4;

    /// <summary>The default margin of a page.</summary>
    internal const double PageMargin = 48;

    /// <summary>The default gap between pages.</summary>
    internal const double PageGap = 20;

    /// <summary>The default font size of a document.</summary>
    internal const double DocumentFont = 14;

    /// <summary>The default side of a star.</summary>
    internal const double StarSide = 24;

    /// <summary>The default value of a square slider.</summary>
    internal const double Middle = 0.5;

    /// <summary>The default side of a square slider's thumb.</summary>
    internal const double ThumbSide = 16;

    /// <summary>The default number of stars.</summary>
    internal const int Stars = 5;

    /// <summary>The default size of a page.</summary>
    internal static readonly Size Page = new(794, 1123);

    /// <summary>The default margins of a page.</summary>
    internal static readonly Thickness Margins = new(PageMargin);

    /// <summary>Lists the rows that do not match, so that a failure names them.</summary>
    /// <returns>The names with what was found.</returns>
    internal static string Failures()
    {
        var failures = new System.Text.StringBuilder();
        foreach (var (property, name, owner, read, expected) in Properties())
        {
            var found = read();
            if (property.Name != name || property.OwnerType != owner || !Equals(found, expected))
            {
                _ = failures.Append(owner.Name).Append('.').Append(name).Append(" is ").Append(found).Append("; ");
            }
        }

        return failures.ToString();
    }

    /// <summary>Gets each property with its name, owner, how to read it from a new control and its default.</summary>
    /// <returns>The rows.</returns>
    internal static RegisteredProperty[] Properties() =>
        [.. Group1(), .. Group2(), .. Group3(), .. Group4()];

    /// <summary>Gets the property rows of group 1.</summary>
    /// <returns>Those rows.</returns>
    internal static RegisteredProperty[] Group1() =>
    [
        new(AlarmBanner.AcknowledgeCommandProperty, "AcknowledgeCommand", typeof(AlarmBanner), static () => new AlarmBanner().AcknowledgeCommand is not null, true),
        new(AlarmBanner.CloseCommandProperty, "CloseCommand", typeof(AlarmBanner), static () => new AlarmBanner().CloseCommand is not null, true),
        new(AppBar.AppBarLeftProperty, "AppBarLeft", typeof(AppBar), static () => new AppBar().AppBarLeft?.Count, 0),
        new(AppBar.AppBarRightProperty, "AppBarRight", typeof(AppBar), static () => new AppBar().AppBarRight?.Count, 0),
        new(BBCodeBlock.ResourceLimitsProperty, nameof(BBCodeBlock.ResourceLimits), typeof(BBCodeBlock), static () => new BBCodeBlock().ResourceLimits, null),
        new(BreadcrumbBar.TemplateButtonCommandProperty, "TemplateButtonCommand", typeof(BreadcrumbBar), static () => new BreadcrumbBar().TemplateButtonCommand is not null, true),
        new(BreadcrumbBarItem.SelfProperty, "Self", typeof(BreadcrumbBarItem), static () => IsSelf(new()), true),
        new(BreadcrumbBarItem.NavigationTypeProperty, nameof(BreadcrumbBarItem.NavigationType), typeof(BreadcrumbBarItem), static () => new BreadcrumbBarItem().NavigationType, null),
        new(BusyOverlay.OperationProperty, "Operation", typeof(BusyOverlay), static () => new BusyOverlay().Operation, null),
        new(Card.HasFooterProperty, "HasFooter", typeof(Card), static () => new Card().HasFooter, false),
        new(Card.HasHeaderProperty, "HasHeader", typeof(Card), static () => new Card().HasHeader, false),
        new(CardColor.CardBrushProperty, "CardBrush", typeof(CardColor), static () => ColourOf(new CardColor().CardBrush), default(Color)),
        new(Chip.ModelProperty, "Model", typeof(Chip), static () => new Chip().Model, null),
        new(ChipGroup.GroupStateProperty, "GroupState", typeof(ChipGroup), static () => new ChipGroup().GroupState, null),
        new(ColorPicker.ColorProperty, nameof(Color), typeof(ColorPicker), static () => new ColorPicker().Color, Colors.Red),
        new(ColorPicker.RedProperty, "Red", typeof(ColorPicker), static () => new ColorPicker().Red, byte.MaxValue),
        new(ColorPicker.GreenProperty, "Green", typeof(ColorPicker), static () => new ColorPicker().Green, byte.MinValue),
        new(ColorPicker.BlueProperty, "Blue", typeof(ColorPicker), static () => new ColorPicker().Blue, byte.MinValue),
        new(ColorPicker.AlphaProperty, "Alpha", typeof(ColorPicker), static () => new ColorPicker().Alpha, byte.MaxValue),
        new(ColorPicker.IsAlphaEnabledProperty, "IsAlphaEnabled", typeof(ColorPicker), static () => new ColorPicker().IsAlphaEnabled, true),
        new(ColorPicker.HexValueProperty, "HexValue", typeof(ColorPicker), static () => new ColorPicker().HexValue, "#FFFF0000"),
        new(ColorSelector.SelectedColorProperty, "SelectedColor", typeof(ColorSelector), static () => new ColorSelector().SelectedColor, Colors.Red),
        new(ColorSelector.HueProperty, "Hue", typeof(ColorSelector), static () => new ColorSelector().Hue, 0D),
        new(ColorSelector.SaturationProperty, "Saturation", typeof(ColorSelector), static () => new ColorSelector().Saturation, 1D),
        new(ColorSelector.BrightnessProperty, "Brightness", typeof(ColorSelector), static () => new ColorSelector().Brightness, 1D),
        new(ColorSelector.AlphaProperty, "Alpha", typeof(ColorSelector), static () => new ColorSelector().Alpha, 1D),
        new(ColorSelector.HueColorProperty, "HueColor", typeof(ColorSelector), static () => new ColorSelector().HueColor, Colors.Red),
        new(ContentDialog.TitleTemplateProperty, "TitleTemplate", typeof(ContentDialog), static () => new ContentDialog().TitleTemplate, null),
        new(DataFilterPanel.SubmittedQueryStateProperty, "SubmittedQueryState", typeof(DataFilterPanel), static () => new DataFilterPanel().SubmittedQueryState, null),
        new(DataPager.PaginationStateProperty, nameof(PaginationState), typeof(DataPager), static () => new DataPager().PaginationState, null),
    ];

    /// <summary>Gets the property rows of group 2.</summary>
    /// <returns>Those rows.</returns>
    internal static RegisteredProperty[] Group2() =>
    [
        new(DataPager.CurrentRequestProperty, "CurrentRequest", typeof(DataPager), static () => new DataPager().CurrentRequest, null),
        new(DataPager.QueryStateProperty, nameof(SearchBox.QueryState), typeof(DataPager), static () => new DataPager().QueryState, null),
        new(DateTimeRangePicker.CurrentRangeProperty, "CurrentRange", typeof(DateTimeRangePicker), static () => new DateTimeRangePicker().CurrentRange is not null, true),
        new(EmptyState.ModelProperty, "Model", typeof(EmptyState), static () => new EmptyState().Model, null),
        new(FilterBar.QueryStateProperty, nameof(SearchBox.QueryState), typeof(FilterBar), static () => new FilterBar().QueryState, null),
        new(FormattedTextPresenter.ResourceLimitsProperty, nameof(BBCodeBlock.ResourceLimits), typeof(FormattedTextPresenter), static () => new FormattedTextPresenter().ResourceLimits, null),
        new(IconSource.ForegroundProperty, "Foreground", typeof(IconSource), static () => ColourOf(new PlainIconSource().Foreground), Colors.Black),
        new(IconSourceElement.IconSourceProperty, nameof(IconSource), typeof(IconSourceElement), static () => new IconSourceElement().IconSource, null),
        new(ImageIcon.SourceProperty, "Source", typeof(ImageIcon), static () => new ImageIcon().Source, null),
        new(NavigationUserControl.ViewModelProperty, "ViewModel", typeof(NavigationUserControl), static () => new NavigationUserControl().ViewModel, null),
        new(NavigationUserControl.NavigateBackIsEnabledProperty, "NavigateBackIsEnabled", typeof(NavigationUserControl), static () => new NavigationUserControl().NavigateBackIsEnabled, true),
        new(NavigationUserControl.NavigationFrameProperty, "NavigationFrame", typeof(NavigationUserControl), static () => new NavigationUserControl().NavigationFrame, null),
        new(NavigationView.ContentProperty, "Content", typeof(NavigationView), static () => new NavigationView().Content, null),
        new(NavigationView.IsBackEnabledProperty, "IsBackEnabled", typeof(NavigationView), static () => new NavigationView().IsBackEnabled, false),
        new(NavigationViewItem.MenuItemsProperty, "MenuItems", typeof(NavigationViewItem), static () => new NavigationViewItem().MenuItems.Count, 0),
        new(NumberPad.ValueProperty, "Value", typeof(NumberPad), static () => new NumberPad().Value, string.Empty),
        new(NumberPad.ButtonSizeProperty, "ButtonSize", typeof(NumberPad), static () => new NumberPad().ButtonSize, ButtonSide),
        new(NumberPad.SpacingProperty, "Spacing", typeof(NumberPad), static () => new NumberPad().Spacing, Gap),
        new(NumberPad.ShowDecimalProperty, "ShowDecimal", typeof(NumberPad), static () => new NumberPad().ShowDecimal, true),
        new(NumberPad.NumberPressedCommandProperty, "NumberPressedCommand", typeof(NumberPad), static () => new NumberPad().NumberPressedCommand, null),
        new(PagedDocumentPresenter.PageSizeProperty, "PageSize", typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter().PageSize, Page),
        new(PagedDocumentPresenter.PagePaddingProperty, "PagePadding", typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter().PagePadding, Margins),
        new(PagedDocumentPresenter.PageSpacingProperty, "PageSpacing", typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter().PageSpacing, PageGap),
        new(PagedDocumentPresenter.DefaultFontSizeProperty, "DefaultFontSize", typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter().DefaultFontSize, DocumentFont),
        new(PagedDocumentPresenter.ResourceLimitsProperty, nameof(BBCodeBlock.ResourceLimits), typeof(PagedDocumentPresenter), static () => new PagedDocumentPresenter().ResourceLimits, null),
        new(PasswordBox.PasswordProperty, "Password", typeof(PasswordBox), static () => new PasswordBox().Password, string.Empty),
        new(PasswordBox.PasswordCharProperty, "PasswordChar", typeof(TextBox), static () => new PasswordBox().PasswordChar, '\u25CF'), // black circle
        new(PasswordBox.IsPasswordRevealedProperty, "IsPasswordRevealed", typeof(PasswordBox), static () => new PasswordBox().IsPasswordRevealed, false),
        new(PasswordBox.RevealButtonEnabledProperty, "RevealButtonEnabled", typeof(PasswordBox), static () => new PasswordBox().RevealButtonEnabled, true),
        new(PasswordBox.RevealPasswordProperty, "RevealPassword", typeof(TextBox), static () => new PasswordBox().RevealPassword, false),
    ];

    /// <summary>Gets the property rows of group 3.</summary>
    /// <returns>Those rows.</returns>
    internal static RegisteredProperty[] Group3() =>
    [
        new(ProcessValueIndicator.StateProperty, "State", typeof(ProcessValueIndicator), static () => new ProcessValueIndicator().State, null),
        new(ProcessValueIndicator.LabelProperty, nameof(ProcessValueIndicator.Label), typeof(ProcessValueIndicator), static () => new ProcessValueIndicator().Label, "Process value"),
        new(ProcessValueIndicator.DisplayTextProperty, "DisplayText", typeof(ProcessValueIndicator), static () => new ProcessValueIndicator().DisplayText, "\u2014"), // em dash
        new(ProcessValueIndicator.StatusTextProperty, "StatusText", typeof(ProcessValueIndicator), static () => new ProcessValueIndicator().StatusText, "Bad quality"),
        new(ProcessValueIndicator.PercentageProperty, "Percentage", typeof(ProcessValueIndicator), static () => new ProcessValueIndicator().Percentage, 0D),
        new(ProcessValueIndicator.NormalizedValueProperty, "NormalizedValue", typeof(ProcessValueIndicator), static () => new ProcessValueIndicator().NormalizedValue, 0D),
        new(ProcessValueIndicator.HasValidValueProperty, "HasValidValue", typeof(ProcessValueIndicator), static () => new ProcessValueIndicator().HasValidValue, false),
        new(ProcessValueIndicator.IsAlarmProperty, "IsAlarm", typeof(ProcessValueIndicator), static () => new ProcessValueIndicator().IsAlarm, false),
        new(ProcessValueIndicator.StatusProperty, "Status", typeof(ProcessValueIndicator), static () => new ProcessValueIndicator().Status, ProcessValueStatus.BadQuality),
        new(RatingControl.ValueProperty, "Value", typeof(RatingControl), static () => new RatingControl().Value, 0D),
        new(RatingControl.MaxRatingProperty, "MaxRating", typeof(RatingControl), static () => new RatingControl().MaxRating, Stars),
        new(RatingControl.HalfStarEnabledProperty, "HalfStarEnabled", typeof(RatingControl), static () => new RatingControl().HalfStarEnabled, true),
        new(RatingControl.StarSizeProperty, "StarSize", typeof(RatingControl), static () => new RatingControl().StarSize, StarSide),
        new(RatingControl.StarSpacingProperty, "StarSpacing", typeof(RatingControl), static () => new RatingControl().StarSpacing, Gap),
        new(RatingControl.FilledBrushProperty, "FilledBrush", typeof(RatingControl), static () => ColourOf(new RatingControl().FilledBrush), Colors.Gold),
        new(RatingControl.UnfilledBrushProperty, "UnfilledBrush", typeof(RatingControl), static () => ColourOf(new RatingControl().UnfilledBrush), Colors.Gray),
        new(RatingControl.IsReadOnlyProperty, "IsReadOnly", typeof(RatingControl), static () => new RatingControl().IsReadOnly, false),
        new(ReactiveFormField.MessagesProperty, "Messages", typeof(ReactiveFormField), static () => new ReactiveFormField().Messages, null),
        new(RichTextBox.PageSizeProperty, "PageSize", typeof(RichTextBox), static () => new RichTextBox().PageSize, Page),
        new(RichTextBox.PagePaddingProperty, "PagePadding", typeof(RichTextBox), static () => new RichTextBox().PagePadding, Margins),
        new(RichTextBox.PageSpacingProperty, "PageSpacing", typeof(RichTextBox), static () => new RichTextBox().PageSpacing, PageGap),
        new(SearchBox.QueryStateProperty, nameof(SearchBox.QueryState), typeof(SearchBox), static () => new SearchBox().QueryState, null),
        new(SegmentedControl.SelectionStateProperty, "SelectionState", typeof(SegmentedControl), static () => new SegmentedControl().SelectionState, null),
        new(SnackbarPresenter.SnackbarContentProperty, "SnackbarContent", typeof(SnackbarPresenter), static () => new SnackbarPresenter().SnackbarContent, null),
        new(SnackbarPresenter.ResourceLimitsProperty, nameof(BBCodeBlock.ResourceLimits), typeof(SnackbarPresenter), static () => new SnackbarPresenter().ResourceLimits, null),
        new(SquareSlider.ValueXProperty, "ValueX", typeof(SquareSlider), static () => new SquareSlider().ValueX, Middle),
        new(SquareSlider.ValueYProperty, "ValueY", typeof(SquareSlider), static () => new SquareSlider().ValueY, Middle),
        new(SquareSlider.MinimumXProperty, "MinimumX", typeof(SquareSlider), static () => new SquareSlider().MinimumX, 0D),
        new(SquareSlider.MaximumXProperty, "MaximumX", typeof(SquareSlider), static () => new SquareSlider().MaximumX, 1D),
        new(SquareSlider.MinimumYProperty, "MinimumY", typeof(SquareSlider), static () => new SquareSlider().MinimumY, 0D),
    ];

    /// <summary>Gets the property rows of group 4.</summary>
    /// <returns>Those rows.</returns>
    internal static RegisteredProperty[] Group4() =>
    [
        new(SquareSlider.MaximumYProperty, "MaximumY", typeof(SquareSlider), static () => new SquareSlider().MaximumY, 1D),
        new(SquareSlider.ThumbSizeProperty, "ThumbSize", typeof(SquareSlider), static () => new SquareSlider().ThumbSize, ThumbSide),
        new(SquareSlider.ThumbBrushProperty, "ThumbBrush", typeof(SquareSlider), static () => ColourOf(new SquareSlider().ThumbBrush), Colors.White),
        new(Stepper.StateProperty, "State", typeof(Stepper), static () => new Stepper().State, null),
        new(Controls.TextBox.CurrentPlaceholderEnabledProperty, "CurrentPlaceholderEnabled", typeof(Controls.TextBox), static () => new Controls.TextBox().CurrentPlaceholderEnabled, true),
        new(Controls.TextBox.ShowClearButtonProperty, "ShowClearButton", typeof(Controls.TextBox), static () => new Controls.TextBox().ShowClearButton, false),
        new(Controls.TextBox.TemplateButtonCommandProperty, "TemplateButtonCommand", typeof(Controls.TextBox), static () => new Controls.TextBox().TemplateButtonCommand is not null, true),
        new(ThemeSwitcher.CurrentStateProperty, "CurrentState", typeof(ThemeSwitcher), static () => new ThemeSwitcher().CurrentState is not null, true),
        new(ThemeSwitcher.ThemeServiceProperty, nameof(ThemeService), typeof(ThemeSwitcher), static () => new ThemeSwitcher().ThemeService, null),
        new(TreeGrid.HeadersProperty, "Headers", typeof(TreeGrid), static () => new TreeGrid().Headers?.Count, 0),
        new(ValidationSummary.SummaryStateProperty, "SummaryState", typeof(ValidationSummary), static () => new ValidationSummary().SummaryState, null),
    ];

    /// <summary>Gets each routed event with its name, owner, a control that raises it and how to listen.</summary>
    /// <returns>The rows.</returns>
    internal static RegisteredEvent[] Events() =>
    [
        new(ContentDialog.OpenedEvent, "Opened", typeof(ContentDialog), static () => new ContentDialog(), static (c, heard) => ((ContentDialog)c).Opened += (_, _) => heard()),
        new(NavigationView.PaneOpenedEvent, "PaneOpened", typeof(NavigationView), static () => new NavigationView(), static (c, heard) => ((NavigationView)c).PaneOpened += (_, _) => heard()),
        new(NavigationView.PaneClosedEvent, "PaneClosed", typeof(NavigationView), static () => new NavigationView(), static (c, heard) => ((NavigationView)c).PaneClosed += (_, _) => heard()),
        new(
            NavigationView.SelectionChangedEvent,
            "SelectionChanged",
            typeof(NavigationView),
            static () => new NavigationView(),
            static (c, heard) => ((NavigationView)c).SelectionChanged += (_, _) => heard()),
        new(NavigationView.ItemInvokedEvent, "ItemInvoked", typeof(NavigationView), static () => new NavigationView(), static (c, heard) => ((NavigationView)c).ItemInvoked += (_, _) => heard()),
        new(NumberPad.NumberPressedEvent, "NumberPressed", typeof(NumberPad), static () => new NumberPad(), static (c, heard) => ((NumberPad)c).NumberPressed += (_, _) => heard()),
        new(PasswordBox.PasswordChangedEvent, "PasswordChanged", typeof(PasswordBox), static () => new PasswordBox(), static (c, heard) => ((PasswordBox)c).PasswordChanged += (_, _) => heard()),
        new(ThumbRate.StateChangedEvent, "StateChanged", typeof(ThumbRate), static () => new ThumbRate(), static (c, heard) => ((ThumbRate)c).StateChanged += (_, _) => heard()),
    ];

    /// <summary>Gets the colour of a solid brush.</summary>
    /// <param name="brush">The brush.</param>
    /// <returns>The colour, or nothing for another brush.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Color? ColourOf(IBrush? brush) => (brush as ISolidColorBrush)?.Color;

    /// <summary>Determines whether an item's self is itself.</summary>
    /// <param name="item">The item.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool IsSelf(BreadcrumbBarItem item) => ReferenceEquals(item.Self, item);

    /// <summary>The plainest icon source.</summary>
    internal sealed class PlainIconSource : IconSource
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public override IIconElement CreateIconElement() => new SymbolIcon();
    }
}
