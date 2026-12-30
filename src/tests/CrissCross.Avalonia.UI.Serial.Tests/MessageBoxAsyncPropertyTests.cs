// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Window = CrissCross.Reactive.Avalonia.UI.Controls.Window;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using Window = CrissCross.Avalonia.UI.Controls.Window;
#endif
using static CrissCross.Avalonia.UI.Tests.DialogLifecyclePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>MessageBoxAsync</c>.</summary>
public sealed class MessageBoxAsyncPropertyTests
{
    /// <summary>Checks each short form shows its text, title and the one button asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ShowAsync_ShowsTheButtonAskedFor()
    {
        Gen.Select(Gen.Int[0, Overloads - 1], Gen.Enum<MessageBoxButton>(), Gen.Char['a', 'z'].Array[1, BoxEnds], Drawn.Of).Sample(Asks, iter: Samples, threads: 1);

        await Assert.That(Asks(0, MessageBoxButton.Primary, ['a'])).IsTrue();
    }
}
