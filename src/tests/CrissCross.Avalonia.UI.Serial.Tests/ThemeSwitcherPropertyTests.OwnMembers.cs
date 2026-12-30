// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ThemeSwitcher</c>.</summary>
public sealed partial class ThemeSwitcherPropertyTests
{
    /// <summary>Checks a choice applied by either route is selected and described by the state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ApplyChoiceAndApplyThemeCommandAndCreateState_FollowTheChoice() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ThemeChoice>(), Gen.Bool, Drawn.Of).Sample(
            static (choice, byCommand) =>
            {
                ThemeSwitcher switcher = new() { SupportsHighContrast = true };
                if (byCommand)
                {
                    switcher.ApplyThemeCommand.Execute(choice);
                }
                else
                {
                    switcher.ApplyChoice(choice);
                }

                var state = switcher.CreateState();
                return switcher.SelectedChoice == choice && state.SelectedChoice == choice
                    && state.SystemChoice == switcher.SystemChoice && state.SupportsHighContrast;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
