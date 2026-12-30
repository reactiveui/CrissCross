// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
#if REACTIVELIST_REACTIVE
using NativeTextBox = CrissCross.Reactive.Avalonia.UI.Controls.TextBox;
#else
using NativeTextBox = CrissCross.Avalonia.UI.Controls.TextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TextBox</c>.</summary>
public sealed partial class TextBoxPropertyTests
{
    /// <summary>Checks a subclass can show and hide the clear button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ShowClearButton_IsSetBySubclasses() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static shown =>
            {
                ClearButtonTextBox box = new();
                box.Show(shown);
                return box.ShowClearButton == shown;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A box whose clear button a test sets.</summary>
    [System.Diagnostics.DebuggerDisplay("ClearButtonTextBox: {ShowClearButton}")]
    private sealed class ClearButtonTextBox : NativeTextBox
    {
        /// <summary>Sets the clear button.</summary>
        /// <param name="shown">Whether it shows.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Show(bool shown) => ShowClearButton = shown;
    }
}
