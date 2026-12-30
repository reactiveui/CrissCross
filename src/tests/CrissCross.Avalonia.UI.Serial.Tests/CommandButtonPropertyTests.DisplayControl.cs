// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Arc = CrissCross.Reactive.Avalonia.UI.Controls.Arc;
#else
using CrissCross.Avalonia.UI.Controls;
using Arc = CrissCross.Avalonia.UI.Controls.Arc;
#endif
using static CrissCross.Avalonia.UI.Tests.DisplayControlPropertyFixtures;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CommandButton</c>.</summary>
public sealed partial class CommandButtonPropertyTests
{
    /// <summary>Checks the busy flag, executing state, chip and window chrome follow what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Indicators_FollowWhatTheyAreGiven()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (active, selected, removable, extends) =>
            {
                var overlay = new ExposedOverlay { Operation = new(active ? "Working" : " ") };
                var button = new ExposedButton { IsExecuting = active };
                var model = new ChipModel("key", "Chip", new() { IsSelected = selected, IsRemovable = removable, IsEnabled = active });
                var chip = new ExposedChip { Model = model };
                var window = new ExposedWindow { ExtendsContentIntoTitleBar = extends };
                return Every.One(
                    overlay.IsBusy == active && overlay.Changes == 1,
                    button.State == (active ? CommandButtonState.Executing : new CommandButton().State),
                    button.Changes == (active ? 1 : 0),
                    chip.Text == model.Text && chip.IsSelected == selected && chip.IsRemovable == removable && chip.IsEnabled == active,
                    chip.Changes == 1,
                    window.ExtendClientAreaToDecorationsHint == extends,
                    window.Changes == (extends ? 1 : 0));
            },
            threads: 1);

        await Assert.That(new FluentWindow().TransparencyLevelHint).Count().IsEqualTo(new[] { WindowTransparencyLevel.Mica, WindowTransparencyLevel.AcrylicBlur }.Length);
    }
}
