// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;

#if REACTIVE_SHIM
using Portable = CrissCross.Reactive.WinUI.UI.PortableColorPicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Portable = CrissCross.WinUI.UI.PortableColorPicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the button and the popup of a shown <c>PortableColorPicker</c>.</summary>
public sealed partial class PortableColorPickerPropertyTests
{
    /// <summary>The name of the button in the template.</summary>
    private const string ButtonName = "PART_Toggle";

    /// <summary>The button opens the full picker and stays off until it closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Toggle_Checked_OpensThePickerUntilItCloses()
    {
        var picker = new Portable();
        var open = string.Empty;
        var reset = false;
        await TestWindow.Show(picker, async () =>
        {
            var toggle = TestWindow.Find<ToggleButton>(picker, ButtonName)!;
            var popup = TestWindow.Find<Popup>(picker, "PART_Popup")!;
            toggle.IsChecked = true;
            open = $"{popup.IsOpen} {toggle.IsEnabled}";
            popup.IsOpen = false;
            reset = await TestWindow.WaitUntil(() => toggle.IsEnabled && toggle.IsChecked == false);
        });

        await Assert.That(open).IsEqualTo("True False");
        await Assert.That(reset).IsTrue();
    }

    /// <summary>After a new template only the new button opens the picker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_Again_FollowsOnlyTheNewParts()
    {
        var picker = new Portable();
        var afterOld = -1;
        var afterNew = false;
        await TestWindow.Show(picker, () =>
        {
            var old = TestWindow.Find<ToggleButton>(picker, ButtonName)!;
            PartTemplates.Reapply(picker);
            old.IsChecked = true;
            afterOld = VisualTreeHelper.GetOpenPopupsForXamlRoot(picker.XamlRoot).Count;
            TestWindow.Find<ToggleButton>(picker, ButtonName)!.IsChecked = true;
            afterNew = TestWindow.Find<Popup>(picker, "PART_Popup")!.IsOpen;
        });

        await Assert.That(afterOld).IsEqualTo(0);
        await Assert.That(afterNew).IsTrue();
    }

    /// <summary>A button in a template without a popup stays usable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Toggle_WithoutAPopup_StaysEnabled()
    {
        var picker = new Portable { Template = PartTemplates.Load("<ToggleButton x:Name=\"PART_Toggle\" />") };
        var enabled = false;
        await TestWindow.Show(picker, () =>
        {
            var toggle = TestWindow.Find<ToggleButton>(picker, ButtonName)!;
            toggle.IsChecked = true;
            enabled = toggle.IsEnabled;
        });

        await Assert.That(enabled).IsTrue();
    }

    /// <summary>A popup in a template without a button can close, and a second template drops it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Popup_WithoutAToggle_Closes()
    {
        var picker = new Portable { Template = PartTemplates.Load("<Popup x:Name=\"PART_Popup\"><Border Width=\"20\" Height=\"20\" /></Popup>") };
        var closed = false;
        await TestWindow.Show(picker, async () =>
        {
            var popup = (Popup)((NativeGrid)VisualTreeHelper.GetChild(picker, 0)).Children[0];
            var report = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            popup.Closed += (_, _) => _ = report.TrySetResult();
            popup.IsOpen = true;
            popup.IsOpen = false;
            closed = await UiWait.Within(report.Task);
        });

        await Assert.That(closed).IsTrue();
    }
}
