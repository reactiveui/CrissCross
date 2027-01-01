// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a paste does to the value.</summary>
public sealed partial class NumberBoxTests
{
    /// <summary>The number that is pasted.</summary>
    private const int Pasted = 42;

    /// <summary>The text of a paste becomes the value at once, and a cancelled paste or one into a read only box does not.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ExpectPaste_NextTextChange_IsReadUnlessCancelledOrReadOnly()
    {
        var box = new PasteBox();
        var seen = string.Empty;

        await TestWindow.Show(box, async () =>
        {
            var changes = box.Changes;
            box.ExpectPaste(true);
            box.Text = $"{Pasted}";
            _ = await TestWindow.WaitUntil(() => box.Changes > changes);
            var pasted = box.Value;

            changes = box.Changes;
            box.ExpectPaste(false);
            box.Text = "7";
            _ = await TestWindow.WaitUntil(() => box.Changes > changes);
            var cancelled = box.Value;

            changes = box.Changes;
            box.IsReadOnly = true;
            box.ExpectPaste(true);
            box.Text = "8";
            _ = await TestWindow.WaitUntil(() => box.Changes > changes);
            seen = $"{pasted} {cancelled} {box.Value}";
        });

        await Assert.That(seen).IsEqualTo($"{Pasted} {Pasted} {Pasted}");
    }

    /// <summary>Only a paste that nothing cancelled puts its text in the box.</summary>
    /// <param name="isHandled">Whether the paste was cancelled, or null without event data.</param>
    /// <param name="expected">Whether the text goes in.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(null, false)]
    public async Task PasteInserts_OnlyWhenNotCancelled(bool? isHandled, bool expected) =>
        await Assert.That(NumberBox.PasteInserts(isHandled)).IsEqualTo(expected);

    /// <summary>A box that counts its text changes.</summary>
    private sealed partial class PasteBox : NumberBox
    {
        /// <summary>Gets how often the text changed.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnTextChanged(Microsoft.UI.Xaml.Controls.TextChangedEventArgs e)
        {
            base.OnTextChanged(e);
            Changes++;
        }
    }
}
