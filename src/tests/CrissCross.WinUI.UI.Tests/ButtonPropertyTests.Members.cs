// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using Button = CrissCross.Reactive.WinUI.UI.Controls.Button;
using IconStates = CrissCross.Reactive.WinUI.UI.Controls.IconStates;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Button = CrissCross.WinUI.UI.Controls.Button;
using IconStates = CrissCross.WinUI.UI.Controls.IconStates;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>Button</c>.</summary>
public sealed partial class ButtonPropertyTests
{
    /// <summary>Each change of the content moves the button to the state for its icon and content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContentChanged_GoesToTheStateOfTheIconAndContent() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Bool, Gen.OneOf(null, string.Empty, "text").Array[1, 4], Drawn.Of),
            static (panel, input) =>
            {
                var (hasIcon, contents) = input;
                var button = new Button { Icon = hasIcon ? new SymbolIcon() : null, Content = "start" };
                _ = ShownSamples.Place(panel, button);
                foreach (var content in contents)
                {
                    button.Content = content;
                    if (ShownSamples.State(button, IconStates.NoIcon, IconStates.IconOnly, IconStates.IconAndContent)
                        is { } state && state != IconStates.GetState(button.Icon, content))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
