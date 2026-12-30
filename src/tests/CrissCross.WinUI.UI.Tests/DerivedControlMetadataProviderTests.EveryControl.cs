// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A subclass of each unsealed themed control, which only code names.</summary>
public sealed partial class DerivedControlMetadataProviderTests
{
    /// <summary>Each themed control with a subclass of it.</summary>
    private static readonly Func<SubclassCase>[] Cases =
    [
        static () => new(nameof(AccessText), static () => new AccessText(), static () => new DerivedAccessText()),
        static () => new(nameof(AlarmBanner), static () => new AlarmBanner(), static () => new DerivedAlarmBanner()),
        static () => new(nameof(Alarms), static () => new Alarms(), static () => new DerivedAlarms()),
        static () => new(nameof(AlphaSlider), static () => new AlphaSlider(), static () => new DerivedAlphaSlider()),
        static () => new(nameof(Anchor), static () => new Anchor(), static () => new DerivedAnchor()),
        static () => new(nameof(AppBar), static () => new AppBar(), static () => new DerivedAppBar()),
        static () => new(nameof(AppBarButton), static () => new AppBarButton(), static () => new DerivedAppBarButton()),
        static () => new(nameof(AsyncCommandButton), static () => new AsyncCommandButton(), static () => new DerivedAsyncCommandButton()),
        static () => new(nameof(AutoSuggestBox), static () => new AutoSuggestBox(), static () => new DerivedAutoSuggestBox()),
        static () => new(nameof(BBCodeBlock), static () => new BBCodeBlock(), static () => new DerivedBBCodeBlock()),
        static () => new(nameof(Badge), static () => new Badge(), static () => new DerivedBadge()),
        static () => new(nameof(BezelButton), static () => new BezelButton(), static () => new DerivedBezelButton()),
        static () => new(nameof(BezelRepeatButton), static () => new BezelRepeatButton(), static () => new DerivedBezelRepeatButton()),
        static () => new(nameof(BezelToggleButton), static () => new BezelToggleButton(), static () => new DerivedBezelToggleButton()),
        static () => new(nameof(BreadcrumbBar), static () => new BreadcrumbBar(), static () => new DerivedBreadcrumbBar()),
        static () => new(nameof(BreadcrumbBarItem), static () => new BreadcrumbBarItem(), static () => new DerivedBreadcrumbBarItem()),
        static () => new(nameof(BusyOverlay), static () => new BusyOverlay(), static () => new DerivedBusyOverlay()),
        static () => new(nameof(Button), static () => new Button(), static () => new DerivedButton()),
        static () => new(nameof(Calendar), static () => new Calendar(), static () => new DerivedCalendar()),
        static () => new(nameof(CalendarDatePicker), static () => new CalendarDatePicker(), static () => new DerivedCalendarDatePicker()),
        static () => new(nameof(Card), static () => new Card(), static () => new DerivedCard()),
        static () => new(nameof(CardAction), static () => new CardAction(), static () => new DerivedCardAction()),
        static () => new(nameof(CardColor), static () => new CardColor(), static () => new DerivedCardColor()),
        static () => new(nameof(CardControl), static () => new CardControl(), static () => new DerivedCardControl()),
        static () => new(nameof(CardExpander), static () => new CardExpander(), static () => new DerivedCardExpander()),
        static () => new(nameof(CheckBox), static () => new CheckBox(), static () => new DerivedCheckBox()),
        static () => new(nameof(CheckBoxModern), static () => new CheckBoxModern(), static () => new DerivedCheckBoxModern()),
        static () => new(nameof(Chip), static () => new Chip(), static () => new DerivedChip()),
        static () => new(nameof(ChipGroup), static () => new ChipGroup(), static () => new DerivedChipGroup()),
        static () => new(nameof(ClientAreaBorder), static () => new ClientAreaBorder(), static () => new DerivedClientAreaBorder()),
        static () => new(nameof(ColorDisplay), static () => new ColorDisplay(), static () => new DerivedColorDisplay()),
        static () => new(nameof(ColorPicker), static () => new ColorPicker(), static () => new DerivedColorPicker()),
        static () => new(nameof(ColorSliders), static () => new ColorSliders(), static () => new DerivedColorSliders()),
        static () => new(nameof(ComboBox), static () => new ComboBox(), static () => new DerivedComboBox()),
        static () => new(nameof(CommandButton), static () => new CommandButton(), static () => new DerivedCommandButton()),
        static () => new(nameof(ContentDialog), static () => new ContentDialog(), static () => new DerivedContentDialog()),
        static () => new(nameof(DataFilterPanel), static () => new DataFilterPanel(), static () => new DerivedDataFilterPanel()),
        static () => new(nameof(DataGrid), static () => new DataGrid(), static () => new DerivedDataGrid()),
        static () => new(nameof(DataPager), static () => new DataPager(), static () => new DerivedDataPager()),
        static () => new(nameof(DateTimePicker), static () => new DateTimePicker(), static () => new DerivedDateTimePicker()),
        static () => new(nameof(DateTimeRangePicker), static () => new DateTimeRangePicker(), static () => new DerivedDateTimeRangePicker()),
        static () => new(nameof(DropDownButton), static () => new DropDownButton(), static () => new DerivedDropDownButton()),
        static () => new(nameof(DynamicScrollBar), static () => new DynamicScrollBar(), static () => new DerivedDynamicScrollBar()),
        static () => new(nameof(DynamicScrollViewer), static () => new DynamicScrollViewer(), static () => new DerivedDynamicScrollViewer()),
        static () => new(nameof(EmptyState), static () => new EmptyState(), static () => new DerivedEmptyState()),
        static () => new(nameof(FilterBar), static () => new FilterBar(), static () => new DerivedFilterBar()),
        static () => new(nameof(FluentNavigationWindowChrome), static () => new FluentNavigationWindowChrome(), static () => new DerivedFluentNavigationWindowChrome()),
        static () => new(nameof(FluentWindowChrome), static () => new FluentWindowChrome(), static () => new DerivedFluentWindowChrome()),
        static () => new(nameof(Flyout), static () => new Flyout(), static () => new DerivedFlyout()),
        static () => new(nameof(GelButton), static () => new GelButton(), static () => new DerivedGelButton()),
        static () => new(nameof(GelRepeatButton), static () => new GelRepeatButton(), static () => new DerivedGelRepeatButton()),
        static () => new(nameof(GelToggleButton), static () => new GelToggleButton(), static () => new DerivedGelToggleButton()),
        static () => new(nameof(GifImage), static () => new GifImage(), static () => new DerivedGifImage()),
        static () => new(nameof(GridViewColumnHeader), static () => new GridViewColumnHeader(), static () => new DerivedGridViewColumnHeader()),
        static () => new(nameof(GroupBox), static () => new GroupBox(), static () => new DerivedGroupBox()),
        static () => new(nameof(HexColorTextBox), static () => new HexColorTextBox(), static () => new DerivedHexColorTextBox()),
        static () => new(nameof(HyperlinkButton), static () => new HyperlinkButton(), static () => new DerivedHyperlinkButton()),
        static () => new(nameof(Image), static () => new Image(), static () => new DerivedImage()),
        static () => new(nameof(InfoBadge), static () => new InfoBadge(), static () => new DerivedInfoBadge()),
        static () => new(nameof(InfoBar), static () => new InfoBar(), static () => new DerivedInfoBar()),
        static () => new(nameof(Label), static () => new Label(), static () => new DerivedLabel()),
        static () => new(nameof(ListView), static () => new ListView(), static () => new DerivedListView()),
        static () => new(nameof(ListViewItem), static () => new ListViewItem(), static () => new DerivedListViewItem()),
        static () => new(nameof(LoadingScreen), static () => new LoadingScreen(), static () => new DerivedLoadingScreen()),
        static () => new(nameof(Menu), static () => new Menu(), static () => new DerivedMenu()),
        static () => new(nameof(MenuBarItem), static () => new MenuBarItem(), static () => new DerivedMenuBarItem()),
        static () => new(nameof(MenuItem), static () => new MenuItem(), static () => new DerivedMenuItem()),
        static () => new(nameof(MessageBoxAsync), static () => new MessageBoxAsync(), static () => new DerivedMessageBoxAsync()),
        static () => new(nameof(MessageBoxChrome), static () => new MessageBoxChrome(), static () => new DerivedMessageBoxChrome()),
        static () => new(nameof(ModernWindowChrome), static () => new ModernWindowChrome(), static () => new DerivedModernWindowChrome()),
        static () => new(nameof(NavigationVMLeft), static () => new NavigationVMLeft(), static () => new DerivedNavigationVMLeft()),
        static () => new(nameof(NavigationVMTop), static () => new NavigationVMTop(), static () => new DerivedNavigationVMTop()),
        static () => new(nameof(NavigationView), static () => new NavigationView(), static () => new DerivedNavigationView()),
        static () => new(nameof(NavigationViewContentPresenter), static () => new NavigationViewContentPresenter(), static () => new DerivedNavigationViewContentPresenter()),
        static () => new(nameof(NavigationViewItem), static () => new NavigationViewItem(), static () => new DerivedNavigationViewItem()),
        static () => new(nameof(NavigationViewItemHeader), static () => new NavigationViewItemHeader(), static () => new DerivedNavigationViewItemHeader()),
        static () => new(nameof(NavigationViewItemSeparator), static () => new NavigationViewItemSeparator(), static () => new DerivedNavigationViewItemSeparator()),
        static () => new(nameof(NumberBox), static () => new NumberBox(), static () => new DerivedNumberBox()),
        static () => new(nameof(NumberPad), static () => new NumberPad(new NumericPushButton()), static () => new DerivedNumberPad(new NumericPushButton())),
        static () => new(nameof(NumericPushButton), static () => new NumericPushButton(), static () => new DerivedNumericPushButton()),
        static () => new(nameof(Page), static () => new Page(), static () => new DerivedPage()),
        static () => new(nameof(PassiveScrollViewer), static () => new PassiveScrollViewer(), static () => new DerivedPassiveScrollViewer()),
        static () => new(nameof(PasswordBox), static () => new PasswordBox(), static () => new DerivedPasswordBox()),
        static () => new(nameof(PersonPicture), static () => new PersonPicture(), static () => new DerivedPersonPicture()),
        static () => new(nameof(PortableColorPicker), static () => new PortableColorPicker(), static () => new DerivedPortableColorPicker()),
        static () => new(nameof(ProcessValueIndicator), static () => new ProcessValueIndicator(), static () => new DerivedProcessValueIndicator()),
        static () => new(nameof(ProgressRing), static () => new ProgressRing(), static () => new DerivedProgressRing()),
        static () => new(nameof(PropertyGridLite), static () => new PropertyGridLite(), static () => new DerivedPropertyGridLite()),
        static () => new(nameof(RadioButton), static () => new RadioButton(), static () => new DerivedRadioButton()),
        static () => new(nameof(RaisedBorder), static () => new RaisedBorder(), static () => new DerivedRaisedBorder()),
        static () => new(nameof(RatingControl), static () => new RatingControl(), static () => new DerivedRatingControl()),
        static () => new(nameof(ReactiveFormField), static () => new ReactiveFormField(), static () => new DerivedReactiveFormField()),
        static () => new(nameof(ReactiveTreeView), static () => new ReactiveTreeView(), static () => new DerivedReactiveTreeView()),
        static () => new(nameof(RichTextBox), static () => new RichTextBox(), static () => new DerivedRichTextBox()),
        static () => new(nameof(SearchBox), static () => new SearchBox(), static () => new DerivedSearchBox()),
        static () => new(nameof(SegmentedControl), static () => new SegmentedControl(), static () => new DerivedSegmentedControl()),
        static () => new(nameof(Separator), static () => new Separator(), static () => new DerivedSeparator()),
        static () => new(nameof(Snackbar), static () => new Snackbar(new SnackbarPresenter()), static () => new DerivedSnackbar(new SnackbarPresenter())),
        static () => new(nameof(SplitButton), static () => new SplitButton(), static () => new DerivedSplitButton()),
        static () => new(nameof(SquarePicker), static () => new SquarePicker(), static () => new DerivedSquarePicker()),
        static () => new(nameof(StandardColorPicker), static () => new StandardColorPicker(), static () => new DerivedStandardColorPicker()),
        static () => new(nameof(StatusBar), static () => new StatusBar(), static () => new DerivedStatusBar()),
        static () => new(nameof(StatusBarItem), static () => new StatusBarItem(), static () => new DerivedStatusBarItem()),
        static () => new(nameof(StatusBarSeparator), static () => new StatusBarSeparator(), static () => new DerivedStatusBarSeparator()),
        static () => new(nameof(Stepper), static () => new Stepper(), static () => new DerivedStepper()),
        static () => new(nameof(TabView), static () => new TabView(), static () => new DerivedTabView()),
        static () => new(nameof(TabViewItem), static () => new TabViewItem(), static () => new DerivedTabViewItem()),
        static () => new(nameof(TextBlock), static () => new TextBlock(), static () => new DerivedTextBlock()),
        static () => new(nameof(TextBox), static () => new TextBox(), static () => new DerivedTextBox()),
        static () => new(nameof(ThemeSwitcher), static () => new ThemeSwitcher(), static () => new DerivedThemeSwitcher()),
        static () => new(nameof(ThumbRate), static () => new ThumbRate(), static () => new DerivedThumbRate()),
        static () => new(nameof(TimePicker), static () => new TimePicker(), static () => new DerivedTimePicker()),
        static () => new(nameof(TitleBar), static () => new TitleBar(), static () => new DerivedTitleBar()),
        static () => new(nameof(TitleBarButton), static () => new TitleBarButton(), static () => new DerivedTitleBarButton()),
        static () => new(nameof(ToggleButton), static () => new ToggleButton(), static () => new DerivedToggleButton()),
        static () => new(nameof(ToggleSwitch), static () => new ToggleSwitch(), static () => new DerivedToggleSwitch()),
        static () => new(nameof(ToolBar), static () => new ToolBar(), static () => new DerivedToolBar()),
        static () => new(nameof(TreeGrid), static () => new TreeGrid(), static () => new DerivedTreeGrid()),
        static () => new(nameof(TreeGridHeader), static () => new TreeGridHeader(), static () => new DerivedTreeGridHeader()),
        static () => new(nameof(TreeGridItem), static () => new TreeGridItem(), static () => new DerivedTreeGridItem()),
        static () => new(nameof(TreeView), static () => new TreeView(), static () => new DerivedTreeView()),
        static () => new(nameof(TreeViewItem), static () => new TreeViewItem(), static () => new DerivedTreeViewItem()),
        static () => new(nameof(ValidationSummary), static () => new ValidationSummary(), static () => new DerivedValidationSummary()),
        static () => new(nameof(VirtualizingGridView), static () => new VirtualizingGridView(), static () => new DerivedVirtualizingGridView()),
        static () => new(nameof(VirtualizingItemsControl), static () => new VirtualizingItemsControl(), static () => new DerivedVirtualizingItemsControl()),
        static () => new(nameof(WindowChrome), static () => new WindowChrome(), static () => new DerivedWindowChrome()),
    ];

    /// <summary>Gets each themed control with a subclass of it.</summary>
    /// <returns>The cases.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Func<SubclassCase>[] Subclasses() => Cases;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedAccessText : AccessText;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedAlarmBanner : AlarmBanner;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedAlarms : Alarms;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedAlphaSlider : AlphaSlider;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedAnchor : Anchor;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedAppBar : AppBar;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedAppBarButton : AppBarButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedAsyncCommandButton : AsyncCommandButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedAutoSuggestBox : AutoSuggestBox;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedBBCodeBlock : BBCodeBlock;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedBadge : Badge;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedBezelButton : BezelButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedBezelRepeatButton : BezelRepeatButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedBezelToggleButton : BezelToggleButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedBreadcrumbBar : BreadcrumbBar;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedBreadcrumbBarItem : BreadcrumbBarItem;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedBusyOverlay : BusyOverlay;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedButton : Button;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCalendar : Calendar;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCalendarDatePicker : CalendarDatePicker;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCard : Card;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCardAction : CardAction;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCardColor : CardColor;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCardControl : CardControl;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCardExpander : CardExpander;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCheckBox : CheckBox;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCheckBoxModern : CheckBoxModern;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedChip : Chip;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedChipGroup : ChipGroup;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedClientAreaBorder : ClientAreaBorder;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedColorDisplay : ColorDisplay;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedColorPicker : ColorPicker;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedColorSliders : ColorSliders;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedComboBox : ComboBox;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedCommandButton : CommandButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedContentDialog : ContentDialog;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedDataFilterPanel : DataFilterPanel;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedDataGrid : DataGrid;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedDataPager : DataPager;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedDateTimePicker : DateTimePicker;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedDateTimeRangePicker : DateTimeRangePicker;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedDropDownButton : DropDownButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedDynamicScrollBar : DynamicScrollBar;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedDynamicScrollViewer : DynamicScrollViewer;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedEmptyState : EmptyState;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedFilterBar : FilterBar;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedFluentNavigationWindowChrome : FluentNavigationWindowChrome;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedFluentWindowChrome : FluentWindowChrome;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedFlyout : Flyout;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedGelButton : GelButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedGelRepeatButton : GelRepeatButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedGelToggleButton : GelToggleButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedGifImage : GifImage;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedGridViewColumnHeader : GridViewColumnHeader;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedGroupBox : GroupBox;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedHexColorTextBox : HexColorTextBox;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedHyperlinkButton : HyperlinkButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedImage : Image;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedInfoBadge : InfoBadge;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedInfoBar : InfoBar;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedLabel : Label;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedListView : ListView;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedListViewItem : ListViewItem;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedLoadingScreen : LoadingScreen;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedMenu : Menu;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedMenuBarItem : MenuBarItem;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedMenuItem : MenuItem;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedMessageBoxAsync : MessageBoxAsync;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedMessageBoxChrome : MessageBoxChrome;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedModernWindowChrome : ModernWindowChrome;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedNavigationVMLeft : NavigationVMLeft;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedNavigationVMTop : NavigationVMTop;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedNavigationView : NavigationView;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedNavigationViewContentPresenter : NavigationViewContentPresenter;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedNavigationViewItem : NavigationViewItem;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedNavigationViewItemHeader : NavigationViewItemHeader;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedNavigationViewItemSeparator : NavigationViewItemSeparator;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedNumberBox : NumberBox;

    /// <summary>A subclass that no markup names.</summary>
    /// <param name="owner">What the control is made for.</param>
    private sealed class DerivedNumberPad(INumberPadButton owner) : NumberPad(owner);

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedNumericPushButton : NumericPushButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedPage : Page;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedPassiveScrollViewer : PassiveScrollViewer;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedPasswordBox : PasswordBox;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedPersonPicture : PersonPicture;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedPortableColorPicker : PortableColorPicker;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedProcessValueIndicator : ProcessValueIndicator;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedProgressRing : ProgressRing;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedPropertyGridLite : PropertyGridLite;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedRadioButton : RadioButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedRaisedBorder : RaisedBorder;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedRatingControl : RatingControl;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedReactiveFormField : ReactiveFormField;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedReactiveTreeView : ReactiveTreeView;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedRichTextBox : RichTextBox;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedSearchBox : SearchBox;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedSegmentedControl : SegmentedControl;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedSeparator : Separator;

    /// <summary>A subclass that no markup names.</summary>
    /// <param name="owner">What the control is made for.</param>
    private sealed class DerivedSnackbar(SnackbarPresenter owner) : Snackbar(owner);

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedSplitButton : SplitButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedSquarePicker : SquarePicker;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedStandardColorPicker : StandardColorPicker;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedStatusBar : StatusBar;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedStatusBarItem : StatusBarItem;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedStatusBarSeparator : StatusBarSeparator;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedStepper : Stepper;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTabView : TabView;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTabViewItem : TabViewItem;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTextBlock : TextBlock;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTextBox : TextBox;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedThemeSwitcher : ThemeSwitcher;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedThumbRate : ThumbRate;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTimePicker : TimePicker;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTitleBar : TitleBar;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTitleBarButton : TitleBarButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedToggleButton : ToggleButton;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedToggleSwitch : ToggleSwitch;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedToolBar : ToolBar;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTreeGrid : TreeGrid;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTreeGridHeader : TreeGridHeader;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTreeGridItem : TreeGridItem;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTreeView : TreeView;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedTreeViewItem : TreeViewItem;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedValidationSummary : ValidationSummary;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedVirtualizingGridView : VirtualizingGridView;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedVirtualizingItemsControl : VirtualizingItemsControl;

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedWindowChrome : WindowChrome;
}
