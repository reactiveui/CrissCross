// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.NumberBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the hooks of <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>The clear command and a change of the placeholder setting reach their hooks, and a missing paste changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClearButtonClickAndOnPlaceholderEnabledChangedAndOnClipboardPasteAndTemplateButtonCommandProperty_ReachTheHooks() =>
        await Assert.That(await UiProperty.Sample(
            static () => new HookProbe(),
            Gen.Select(Gen.Int[1, 1000], Gen.Bool, Drawn.Of),
            static (box, input) =>
            {
                var (number, placeholder) = input;
                var changes = box.PlaceholderChanges;
                var changed = box.PlaceholderEnabled != placeholder;
                box.PlaceholderEnabled = placeholder;
                box.Value = number;
                var text = box.Text;
                box.ReportPaste();
                var kept = box.Text == text;
                var clears = box.Clears;
                ((System.Windows.Input.ICommand)box.GetValue(Subject.TemplateButtonCommandProperty)).Execute("clear");
                return kept
                    && box.Clears == clears + 1
                    && box.Text.Length == 0
                    && box.PlaceholderChanges == changes + (changed ? 1 : 0);
            })).IsTrue();

    /// <summary>Counts the hooks.</summary>
    private sealed class HookProbe : Subject
    {
        /// <summary>Gets the number of clears.</summary>
        internal int Clears { get; private set; }

        /// <summary>Gets the number of changes of the placeholder setting.</summary>
        internal int PlaceholderChanges { get; private set; }

        /// <summary>Reports a paste without its event data.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void ReportPaste() => OnClipboardPaste(this, null!);

        /// <inheritdoc/>
        protected override void OnClearButtonClick()
        {
            Clears++;
            base.OnClearButtonClick();
        }

        /// <inheritdoc/>
        protected override void OnPlaceholderEnabledChanged()
        {
            PlaceholderChanges++;
            base.OnPlaceholderEnabledChanged();
        }
    }
}
