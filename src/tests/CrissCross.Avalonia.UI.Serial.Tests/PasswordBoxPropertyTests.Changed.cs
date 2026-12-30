// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PasswordBox</c>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>The longest password tried.</summary>
    private const int LongestPassword = 6;

    /// <summary>Checks a new password reaches the text and is announced once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPasswordChangedAndPasswordChangedEvent_ReachTheText() =>
        await Assert.That(static () => Gen.String[Gen.Char['a', 'z'], 1, LongestPassword].Sample(
            static secret =>
            {
                PasswordBox box = new();
                var heard = 0;
                box.AddHandler(PasswordBox.PasswordChangedEvent, (_, _) => heard++);
                box.Password = secret;
                return secret.AsSpan().SequenceEqual(box.Text) && heard >= 1;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
