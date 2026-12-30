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

/// <summary>Tests for <c>MessageBox</c>.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>Checks a message box gives the result of how its window closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MessageBox_GivesTheResultOfHowItClosed()
    {
        Gen.Select(Gen.Int[0, Overloads - 1], Gen.Int[0, BoxEnds - 1], Gen.Bool, Drawn.Of).Sample(Answers, iter: DialogLifecyclePropertyFixtures.Samples, threads: 1);

        await Assert.That(Answers(0, 0, false)).IsTrue();
    }
}
