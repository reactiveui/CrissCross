// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>MessageBox</c>.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>Checks the style key stays one type, which the control is.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task StyleKeyOverride_NamesATypeTheControlIs() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.MessageBox();
                var key = control.StyleKey;
                control.Width = pick;
                return key == control.StyleKey && key.IsInstanceOfType(control);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
