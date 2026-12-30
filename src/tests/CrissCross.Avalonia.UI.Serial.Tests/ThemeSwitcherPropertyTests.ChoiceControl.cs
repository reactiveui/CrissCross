// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.ChoiceControlPropertyFixtures;
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ThemeSwitcher</c>.</summary>
public sealed partial class ThemeSwitcherPropertyTests
{
    /// <summary>Checks a choice sets the theme it stands for and tells the command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ThemeChoice_SetsItsTheme()
    {
        var choice = Gen.OneOf(Gen.Enum<ThemeChoice>().Select(static value => (object?)value), Gen.OneOf(Gen.Const<object?>("dark"), Gen.Const<object?>("no such theme"), Gen.Const(default(object?))));

        Gen.Select(Gen.Select(choice, Gen.Bool, Drawn.Of), Gen.Enum<ApplicationTheme>(), Gen.Bool, Gen.Bool, Drawn.Of).Sample(Sets, iter: ChoiceControlPropertyFixtures.Samples, threads: 1);

        await Assert.That(new ThemeSwitcher().CurrentState!.SelectedChoice).IsEqualTo(ThemeChoice.System);
    }
}
