// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Lists the writable settings that the library's controls declare, without reflection.</summary>
internal static partial class ControlSettings
{
    /// <summary>A number that most settings accept and that differs from their defaults.</summary>
    private const int Number = 3;

    /// <summary>A text that differs from the default of a text setting.</summary>
    private const string Word = "Content";

    /// <summary>Gives each listed setting of a control some other values, then its own value again.</summary>
    /// <param name="control">The control.</param>
    internal static void ChangeAll(Control control)
    {
        ChangeGroup1(control);
        ChangeGroup2(control);
        ChangeGroup3(control);
        ChangeGroup4(control);
        ChangeGroup5(control);
        ChangeGroup6(control);
        ChangeGroup7(control);
        ChangeGroup8(control);
        ChangeGroup9(control);
        ChangeGroup10(control);
        ChangeGroup11(control);
        ChangeGroup12(control);
        ChangeGroup13(control);
        ChangeGroup14(control);
        ChangeGroup15(control);
        ChangeGroup16(control);
        ChangeGroup17(control);
    }

    /// <summary>Changes one setting.</summary>
    /// <typeparam name="T">The type of the setting.</typeparam>
    /// <param name="original">The value of the setting now.</param>
    /// <param name="set">Writes the setting.</param>
    /// <param name="values">The other values to give it.</param>
    private static void Change<T>(T original, Action<T> set, params T[] values)
    {
        try
        {
            foreach (var value in values)
            {
                set(value);
            }

            set(original);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            // A setting that refuses a value says so, and keeps working.
        }
    }

    /// <summary>Changes the settings of the controls from BezelRepeatButton to CommandButton.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup1(Control control)
    {
        if (control is BezelRepeatButton bezelRepeatButton)
        {
            ChangeOfBezelRepeatButton(bezelRepeatButton);
        }

        if (control is VirtualizingGridView virtualizingGridView)
        {
            ChangeOfVirtualizingGridView(virtualizingGridView);
        }

        if (control is BezelButton bezelButton)
        {
            ChangeOfBezelButton(bezelButton);
        }

        if (control is BezelToggleButton bezelToggleButton)
        {
            ChangeOfBezelToggleButton(bezelToggleButton);
        }

        if (control is Controls.CalendarDatePicker calendarDatePicker)
        {
            ChangeOfCalendarDatePicker(calendarDatePicker);
        }

        if (control is CommandButton commandButton)
        {
            ChangeOfCommandButton(commandButton);
        }
    }

    /// <summary>Changes the settings of the controls from CommonRepeatButtonBase to TitleBarButton.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup2(Control control)
    {
        if (control is CommonRepeatButtonBase commonRepeatButtonBase)
        {
            ChangeOfCommonRepeatButtonBase(commonRepeatButtonBase);
        }

        if (control is Controls.DropDownButton dropDownButton)
        {
            ChangeOfDropDownButton(dropDownButton);
        }

        if (control is Controls.HyperlinkButton hyperlinkButton)
        {
            ChangeOfHyperlinkButton(hyperlinkButton);
        }

        if (control is Controls.ListView listView)
        {
            ChangeOfListView(listView);
        }

        if (control is Controls.SplitButton splitButton)
        {
            ChangeOfSplitButton(splitButton);
        }

        if (control is TitleBarButton titleBarButton)
        {
            ChangeOfTitleBarButton(titleBarButton);
        }
    }

    /// <summary>Changes the settings of the controls from TreeViewItem to CommonButtonBase.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup3(Control control)
    {
        if (control is Controls.TreeViewItem treeViewItem)
        {
            ChangeOfTreeViewItem(treeViewItem);
        }

        if (control is Controls.AppBarButton appBarButton)
        {
            ChangeOfAppBarButton(appBarButton);
        }

        if (control is Controls.Button button)
        {
            ChangeOfButton(button);
        }

        if (control is CardAction cardAction)
        {
            ChangeOfCardAction(cardAction);
        }

        if (control is CardControl cardControl)
        {
            ChangeOfCardControl(cardControl);
        }

        if (control is CommonButtonBase commonButtonBase)
        {
            ChangeOfCommonButtonBase(commonButtonBase);
        }
    }

    /// <summary>Changes the settings of the controls from CommonToggleButtonBase to HslColorSlider.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup4(Control control)
    {
        if (control is CommonToggleButtonBase commonToggleButtonBase)
        {
            ChangeOfCommonToggleButtonBase(commonToggleButtonBase);
        }

        if (control is Controls.ListViewItem listViewItem)
        {
            ChangeOfListViewItem(listViewItem);
        }

        if (control is NumericPushButton numericPushButton)
        {
            ChangeOfNumericPushButton(numericPushButton);
        }

        if (control is ToggleButton toggleButton)
        {
            ChangeOfToggleButton(toggleButton);
        }

        if (control is Controls.ToggleSwitch toggleSwitch)
        {
            ChangeOfToggleSwitch(toggleSwitch);
        }

        if (control is UIExtensions.HslColorSlider hslColorSlider)
        {
            ChangeOfHslColorSlider(hslColorSlider);
        }
    }

    /// <summary>Changes the settings of the controls from HsvColorSlider to MessageBoxChrome.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup5(Control control)
    {
        if (control is UIExtensions.HsvColorSlider hsvColorSlider)
        {
            ChangeOfHsvColorSlider(hsvColorSlider);
        }

        if (control is UIExtensions.RgbColorSlider rgbColorSlider)
        {
            ChangeOfRgbColorSlider(rgbColorSlider);
        }

        if (control is CardExpander cardExpander)
        {
            ChangeOfCardExpander(cardExpander);
        }

        if (control is DynamicScrollViewer dynamicScrollViewer)
        {
            ChangeOfDynamicScrollViewer(dynamicScrollViewer);
        }

        if (control is FluentNavigationWindowChrome fluentNavigationWindowChrome)
        {
            ChangeOfFluentNavigationWindowChrome(fluentNavigationWindowChrome);
        }

        if (control is MessageBoxChrome messageBoxChrome)
        {
            ChangeOfMessageBoxChrome(messageBoxChrome);
        }
    }

    /// <summary>Changes the settings of the controls from NavigationViewContentPresenter to PortableColorPicker.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup6(Control control)
    {
        if (control is NavigationViewContentPresenter navigationViewContentPresenter)
        {
            ChangeOfNavigationViewContentPresenter(navigationViewContentPresenter);
        }

        if (control is Controls.NavigationViewItem navigationViewItem)
        {
            ChangeOfNavigationViewItem(navigationViewItem);
        }

        if (control is Controls.NumberBox numberBox)
        {
            ChangeOfNumberBox(numberBox);
        }

        if (control is Controls.TimePicker timePicker)
        {
            ChangeOfTimePicker(timePicker);
        }

        if (control is ModernWindowChrome modernWindowChrome)
        {
            ChangeOfModernWindowChrome(modernWindowChrome);
        }

        if (control is PortableColorPicker portableColorPicker)
        {
            ChangeOfPortableColorPicker(portableColorPicker);
        }
    }

    /// <summary>Changes the settings of the controls from StandardColorPicker to AutoSuggestBox.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup7(Control control)
    {
        if (control is StandardColorPicker standardColorPicker)
        {
            ChangeOfStandardColorPicker(standardColorPicker);
        }

        if (control is UIExtensions.PreviewColorSlider previewColorSlider)
        {
            ChangeOfPreviewColorSlider(previewColorSlider);
        }

        if (control is AlphaSlider alphaSlider)
        {
            ChangeOfAlphaSlider(alphaSlider);
        }

        if (control is ColorSliders colorSliders)
        {
            ChangeOfColorSliders(colorSliders);
        }

        if (control is AlarmBanner alarmBanner)
        {
            ChangeOfAlarmBanner(alarmBanner);
        }

        if (control is Controls.AutoSuggestBox autoSuggestBox)
        {
            ChangeOfAutoSuggestBox(autoSuggestBox);
        }
    }

    /// <summary>Changes the settings of the controls from BBCodeBlock to Card.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup8(Control control)
    {
        if (control is BBCodeBlock bBCodeBlock)
        {
            ChangeOfBBCodeBlock(bBCodeBlock);
        }

        if (control is Badge badge)
        {
            ChangeOfBadge(badge);
        }

        if (control is Controls.BreadcrumbBarItem breadcrumbBarItem)
        {
            ChangeOfBreadcrumbBarItem(breadcrumbBarItem);
        }

        if (control is BusyOverlay busyOverlay)
        {
            ChangeOfBusyOverlay(busyOverlay);
        }

        if (control is Calendar calendar)
        {
            ChangeOfCalendar(calendar);
        }

        if (control is Card card)
        {
            ChangeOfCard(card);
        }
    }

    /// <summary>Changes the settings of the controls from ChipGroup to InfoBar.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup9(Control control)
    {
        if (control is ChipGroup chipGroup)
        {
            ChangeOfChipGroup(chipGroup);
        }

        if (control is Controls.ContentDialog contentDialog)
        {
            ChangeOfContentDialog(contentDialog);
        }

        if (control is DynamicScrollBar dynamicScrollBar)
        {
            ChangeOfDynamicScrollBar(dynamicScrollBar);
        }

        if (control is Controls.Flyout flyout)
        {
            ChangeOfFlyout(flyout);
        }

        if (control is GroupBox groupBox)
        {
            ChangeOfGroupBox(groupBox);
        }

        if (control is Controls.InfoBar infoBar)
        {
            ChangeOfInfoBar(infoBar);
        }
    }

    /// <summary>Changes the settings of the controls from NavigationUserControl to RichTextBox.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup10(Control control)
    {
        if (control is NavigationUserControl navigationUserControl)
        {
            ChangeOfNavigationUserControl(navigationUserControl);
        }

        if (control is IPassiveScrollViewer passiveScrollViewer)
        {
            ChangeOfPassiveScrollViewer(passiveScrollViewer);
        }

        if (control is RaisedBorder raisedBorder)
        {
            ChangeOfRaisedBorder(raisedBorder);
        }

        if (control is Controls.RatingControl ratingControl)
        {
            ChangeOfRatingControl(ratingControl);
        }

        if (control is ReactiveFormField reactiveFormField)
        {
            ChangeOfReactiveFormField(reactiveFormField);
        }

        if (control is RichTextBox richTextBox)
        {
            ChangeOfRichTextBox(richTextBox);
        }
    }

    /// <summary>Changes the settings of the controls from SegmentedControl to WindowChrome.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup11(Control control)
    {
        if (control is SegmentedControl segmentedControl)
        {
            ChangeOfSegmentedControl(segmentedControl);
        }

        if (control is Snackbar snackbar)
        {
            ChangeOfSnackbar(snackbar);
        }

        if (control is Stepper stepper)
        {
            ChangeOfStepper(stepper);
        }

        if (control is Controls.TextBox textBox)
        {
            ChangeOfTextBox(textBox);
        }

        if (control is VirtualizingItemsControl virtualizingItemsControl)
        {
            ChangeOfVirtualizingItemsControl(virtualizingItemsControl);
        }

        if (control is WindowChrome windowChrome)
        {
            ChangeOfWindowChrome(windowChrome);
        }
    }

    /// <summary>Changes the settings of the controls from DualPickerControlBase to CardColor.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup12(Control control)
    {
        if (control is DualPickerControlBase dualPickerControlBase)
        {
            ChangeOfDualPickerControlBase(dualPickerControlBase);
        }

        if (control is HexColorTextBox hexColorTextBox)
        {
            ChangeOfHexColorTextBox(hexColorTextBox);
        }

        if (control is SquarePicker squarePicker)
        {
            ChangeOfSquarePicker(squarePicker);
        }

        if (control is AppBar appBar)
        {
            ChangeOfAppBar(appBar);
        }

        if (control is Alarms alarms)
        {
            ChangeOfAlarms(alarms);
        }

        if (control is CardColor cardColor)
        {
            ChangeOfCardColor(cardColor);
        }
    }

    /// <summary>Changes the settings of the controls from CheckBoxModern to DataPager.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup13(Control control)
    {
        if (control is CheckBoxModern checkBoxModern)
        {
            ChangeOfCheckBoxModern(checkBoxModern);
        }

        if (control is Chip chip)
        {
            ChangeOfChip(chip);
        }

        if (control is CircularGauge circularGauge)
        {
            ChangeOfCircularGauge(circularGauge);
        }

        if (control is Controls.ColorPicker colorPicker)
        {
            ChangeOfColorPicker(colorPicker);
        }

        if (control is DataFilterPanel dataFilterPanel)
        {
            ChangeOfDataFilterPanel(dataFilterPanel);
        }

        if (control is DataPager dataPager)
        {
            ChangeOfDataPager(dataPager);
        }
    }

    /// <summary>Changes the settings of the controls from DateTimeRangePicker to NavigationView.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup14(Control control)
    {
        if (control is DateTimeRangePicker dateTimeRangePicker)
        {
            ChangeOfDateTimeRangePicker(dateTimeRangePicker);
        }

        if (control is GifImage gifImage)
        {
            ChangeOfGifImage(gifImage);
        }

        if (control is Controls.Image image)
        {
            ChangeOfImage(image);
        }

        if (control is Controls.InfoBadge infoBadge)
        {
            ChangeOfInfoBadge(infoBadge);
        }

        if (control is NavigationVMBase navigationVMBase)
        {
            ChangeOfNavigationVMBase(navigationVMBase);
        }

        if (control is Controls.NavigationView navigationView)
        {
            ChangeOfNavigationView(navigationView);
        }
    }

    /// <summary>Changes the settings of the controls from NavigationViewItemHeader to PropertyGridLite.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup15(Control control)
    {
        if (control is Controls.NavigationViewItemHeader navigationViewItemHeader)
        {
            ChangeOfNavigationViewItemHeader(navigationViewItemHeader);
        }

        if (control is NumberPad numberPad)
        {
            ChangeOfNumberPad(numberPad);
        }

        if (control is Controls.PasswordBox passwordBox)
        {
            ChangeOfPasswordBox(passwordBox);
        }

        if (control is Controls.PersonPicture personPicture)
        {
            ChangeOfPersonPicture(personPicture);
        }

        if (control is Controls.ProgressRing progressRing)
        {
            ChangeOfProgressRing(progressRing);
        }

        if (control is PropertyGridLite propertyGridLite)
        {
            ChangeOfPropertyGridLite(propertyGridLite);
        }
    }

    /// <summary>Changes the settings of the controls from SearchBox to TreeGridHeader.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup16(Control control)
    {
        if (control is SearchBox searchBox)
        {
            ChangeOfSearchBox(searchBox);
        }

        if (control is Controls.TextBlock textBlock)
        {
            ChangeOfTextBlock(textBlock);
        }

        if (control is ThemeSwitcher themeSwitcher)
        {
            ChangeOfThemeSwitcher(themeSwitcher);
        }

        if (control is ThumbRate thumbRate)
        {
            ChangeOfThumbRate(thumbRate);
        }

        if (control is Controls.TitleBar titleBar)
        {
            ChangeOfTitleBar(titleBar);
        }

        if (control is TreeGridHeader treeGridHeader)
        {
            ChangeOfTreeGridHeader(treeGridHeader);
        }
    }

    /// <summary>Changes the settings of the controls from DateTimePicker to SquareSlider.</summary>
    /// <param name="control">The control.</param>
    private static void ChangeGroup17(Control control)
    {
        if (control is DateTimePicker dateTimePicker)
        {
            ChangeOfDateTimePicker(dateTimePicker);
        }

        if (control is HueSlider hueSlider)
        {
            ChangeOfHueSlider(hueSlider);
        }

        if (control is SquareSlider squareSlider)
        {
            ChangeOfSquareSlider(squareSlider);
        }
    }
}
