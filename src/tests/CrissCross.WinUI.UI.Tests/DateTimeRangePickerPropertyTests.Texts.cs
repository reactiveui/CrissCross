// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using RangePicker = CrissCross.Reactive.WinUI.UI.Controls.DateTimeRangePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using RangePicker = CrissCross.WinUI.UI.Controls.DateTimeRangePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the texts of a shown <c>DateTimeRangePicker</c>.</summary>
public sealed partial class DateTimeRangePickerPropertyTests
{
    /// <summary>Removing the range clears the range text and the validation text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentRange_Removed_ClearsTheTexts()
    {
        var picker = new RangePicker { Start = DateTimeOffset.UnixEpoch.AddDays(1), End = DateTimeOffset.UnixEpoch };
        var before = false;
        var after = "unset";
        await TestWindow.Show(picker, () =>
        {
            var range = TestWindow.Find<NativeTextBlock>(picker, "PART_RangeText")!;
            var validation = TestWindow.Find<NativeTextBlock>(picker, "PART_ValidationText")!;
            before = range.Text.Length > 0 && validation.Text.Length > 0;
            picker.CurrentRange = null;
            after = range.Text + validation.Text;
        });

        await Assert.That(before).IsTrue();
        await Assert.That(after).IsEmpty();
    }
}
