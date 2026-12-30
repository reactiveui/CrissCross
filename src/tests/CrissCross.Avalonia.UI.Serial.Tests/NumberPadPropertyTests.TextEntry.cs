// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using PasswordBox = CrissCross.Reactive.Avalonia.UI.Controls.PasswordBox;
using TextBox = CrissCross.Reactive.Avalonia.UI.Controls.TextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using PasswordBox = CrissCross.Avalonia.UI.Controls.PasswordBox;
using TextBox = CrissCross.Avalonia.UI.Controls.TextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.TextEntryPropertyFixtures;
using Button = Avalonia.Controls.Button;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NumberPad</c>.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>Checks digits, the decimal point, backspace and clear against a plain string.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NumberPad_BuildsAString()
    {
        Gen.Select(Gen.Int[0, PointByCode].Array[0, Steps], Gen.Bool, Drawn.Of).Sample(Builds, iter: Samples, threads: 1);

        await Assert.That(Builds([1, TextEntryPropertyFixtures.Point, TextEntryPropertyFixtures.Point, TextEntryPropertyFixtures.Backspace, Clear, PointByCode], true)).IsTrue();
    }
}
