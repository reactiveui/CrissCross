// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsAutomationException</c>.</summary>
public sealed class WindowsAutomationExceptionPropertyTests
{
    /// <summary>Checks the exception keeps its message and cause however it is made.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheMessageAndCause() =>
    await Assert.That(static () => Gen.String.Sample(static message =>
    {
        var inner = new InvalidOperationException(message);
        return new WindowsAutomationException(message).Message == message
            && ReferenceEquals(new WindowsAutomationException(message, inner).InnerException, inner)
            && new WindowsAutomationException().InnerException is null;
    })).ThrowsNothing();
}
