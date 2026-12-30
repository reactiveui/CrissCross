// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>AsyncCommandButton</c>.</summary>
public sealed class AsyncCommandButtonTests
{
    /// <summary>Verifies default async-button presentation values are available without a command.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task AsyncCommandButton_DefaultCancelPresentation_IsAvailableWithoutACommand()
    {
        var button = new AsyncCommandButton();

        await Assert.That(button.CancelText).IsEqualTo("Cancel");
        await Assert.That(button.CancelCommand).IsNull();
        await Assert.That(button.State).IsEqualTo(CommandButtonState.Idle);
    }
}
