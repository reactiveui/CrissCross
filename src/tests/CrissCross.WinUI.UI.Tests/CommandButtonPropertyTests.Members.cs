// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using CommandButton = CrissCross.Reactive.WinUI.UI.Controls.CommandButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CommandButton = CrissCross.WinUI.UI.Controls.CommandButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>CommandButton</c>.</summary>
public sealed partial class CommandButtonPropertyTests
{
    /// <summary>A change of the content while nothing runs is shown, and content for another state waits for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContentChanged_ShowsTheContentOfTheState() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Bool, Gen.String[Gen.Char.AlphaNumeric, 1, 8], Drawn.Of),
            static (panel, input) =>
            {
                var (executing, text) = input;
                var button = new CommandButton { ExecutingContent = "busy" };
                _ = ShownSamples.Place(panel, button);
                button.State = executing ? CommandButtonState.Executing : CommandButtonState.Idle;
                button.Content = text;
                var expected = executing ? "busy" : text;
                return ShownSamples.Contains(button, presenter => presenter is ContentPresenter { Content: string shown } && shown == expected);
            })).IsTrue();
}
