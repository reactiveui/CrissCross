// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Library = CrissCross.Reactive.Avalonia.UI.Controls.ContentDialog;
#else
using CrissCross.Avalonia.UI.Controls;
using Library = CrissCross.Avalonia.UI.Controls.ContentDialog;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>Checks a button press and a close each announce what happened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnButtonClickAndOnClosed_RaiseTheirEvents() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ContentDialogButton>(), Gen.Enum<ContentDialogResult>(), Drawn.Of).Sample(
            static (button, result) =>
            {
                ProbeDialog dialog = new();
                ContentDialogButton? pressed = null;
                ContentDialogResult? closed = null;
                var closing = 0;
                dialog.AddHandler(Library.ButtonClickedEvent, (_, args) => pressed = args.Button);
                dialog.AddHandler(Library.ClosedEvent, (_, args) => closed = args.Result);
                dialog.AddHandler(Library.ClosingEvent, (_, _) => closing++);
                dialog.Press(button);
                dialog.Finish(result);
                return pressed == button && closed == result && closing <= 1;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A dialog which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbeDialog: {Title}")]
    private sealed class ProbeDialog : Library
    {
        /// <summary>Presses a button.</summary>
        /// <param name="button">The button.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press(ContentDialogButton button) => OnButtonClick(button);

        /// <summary>Reports a close.</summary>
        /// <param name="result">The result.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Finish(ContentDialogResult result) => OnClosed(result);
    }
}
