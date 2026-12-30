// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NativeComboBox = Microsoft.UI.Xaml.Controls.ComboBox;

#if REACTIVE_SHIM
using PickerType = CrissCross.Reactive.WinUI.UI.PickerType;
using Standard = CrissCross.Reactive.WinUI.UI.StandardColorPicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using PickerType = CrissCross.WinUI.UI.PickerType;
using Standard = CrissCross.WinUI.UI.StandardColorPicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the color model list of a shown <c>StandardColorPicker</c>.</summary>
public sealed partial class StandardColorPickerPropertyTests
{
    /// <summary>The name of the color model list in the template.</summary>
    private const string ModelListName = "PART_PickerType";

    /// <summary>A list without a selection keeps the color model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickerTypeList_Cleared_KeepsTheModel()
    {
        var picker = new Standard { PickerType = PickerType.HSL };
        var shown = 0;

        await TestWindow.Show(picker, () =>
        {
            var list = TestWindow.Find<NativeComboBox>(picker, ModelListName)!;
            list.SelectedIndex = -1;
            shown = list.SelectedIndex;
        });

        await Assert.That(shown).IsEqualTo(-1);
        await Assert.That(picker.PickerType).IsEqualTo(PickerType.HSL);
    }

    /// <summary>After a new template only the new list chooses the color model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_Again_FollowsOnlyTheNewList()
    {
        var picker = new Standard { PickerType = PickerType.HSV };
        var afterOld = PickerType.HSL;
        var afterNew = PickerType.HSV;
        await TestWindow.Show(picker, () =>
        {
            var old = TestWindow.Find<NativeComboBox>(picker, ModelListName)!;
            PartTemplates.Reapply(picker);
            old.SelectedIndex = (int)PickerType.HSL;
            afterOld = picker.PickerType;
            TestWindow.Find<NativeComboBox>(picker, ModelListName)!.SelectedIndex = (int)PickerType.HSL;
            afterNew = picker.PickerType;
        });

        await Assert.That(afterOld).IsEqualTo(PickerType.HSV);
        await Assert.That(afterNew).IsEqualTo(PickerType.HSL);
    }
}
