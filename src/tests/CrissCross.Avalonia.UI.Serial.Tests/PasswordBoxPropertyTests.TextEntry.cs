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

/// <summary>Tests for <c>PasswordBox</c>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>Checks the password and text stay the same, each change is announced, and the eye button reveals it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PasswordBox_KeepsItsPasswordAndText()
    {
        var step = Gen.Select(Gen.Enum<Entry>(), Gen.OneOf(Gen.Const(string.Empty), Gen.Const("abc"), Gen.Const("de")), Drawn.Of);

        step.Array[0, Steps].Sample(Keeps, iter: Samples, threads: 1);

        await Assert.That(Keeps([new(Entry.Password, "abc"), new(Entry.Reveal, string.Empty), new(Entry.Clear, string.Empty)])).IsTrue();
    }
}
