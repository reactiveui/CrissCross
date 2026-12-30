// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>A button click and a close report what was chosen, loading announces the dialog, and the source is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnButtonClickAndOnClosedAndOnLoadedAndOpenedAndTcs_ReportTheDialog() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Enum<ContentDialogButton>(), Gen.Enum<ContentDialogResult>(), Drawn.Of),
            static (_, input) =>
            {
                var (pressed, result) = input;
                var dialog = new ProbeDialog();
                ContentDialogButton? clicked = null;
                ContentDialogResult? closed = null;
                var opened = 0;
                dialog.ButtonClicked += (_, args) => clicked = args.Button;
                dialog.Opened += (_, _) => opened++;
                dialog.Click(pressed);
                dialog.Closed += (_, args) => closed = args.Result;
                dialog.Close(result);
                dialog.Load();
                var source = new TaskCompletionSource<ContentDialogResult>(TaskCreationOptions.RunContinuationsAsynchronously);
                var none = dialog.Source is null;
                dialog.Source = source;
                return clicked == pressed && closed == result && opened == 1 && none && ReferenceEquals(dialog.Source, source);
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbeDialog : ContentDialog
    {
        /// <summary>Gets or sets the source of the result.</summary>
        internal TaskCompletionSource<ContentDialogResult>? Source
        {
            get => Tcs;
            set => Tcs = value;
        }

        /// <summary>Clicks a button.</summary>
        /// <param name="button">The button.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Click(ContentDialogButton button) => OnButtonClick(button);

        /// <summary>Reports the result.</summary>
        /// <param name="result">The result.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Close(ContentDialogResult result) => OnClosed(result);

        /// <summary>Reports that the dialog was loaded.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Load() => OnLoaded();
    }
}
