// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>ContentDialogClosedEventArgs</c> does.</summary>
public sealed class ContentDialogClosedEventArgsPropertyTests
{
    /// <summary>A closed dialog and a clicked button keep what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Closed_KeepsItsValues() =>
        await Assert.That(static () =>
            Gen.Enum<ContentDialogResult>().Sample(static result => new ContentDialogClosedEventArgs { Result = result }.Result == result)).ThrowsNothing();
}
