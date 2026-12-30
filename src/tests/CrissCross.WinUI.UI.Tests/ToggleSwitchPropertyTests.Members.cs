// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ToggleSwitch = CrissCross.Reactive.WinUI.UI.Controls.ToggleSwitch;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ToggleSwitch = CrissCross.WinUI.UI.Controls.ToggleSwitch;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ToggleSwitch</c>.</summary>
public sealed partial class ToggleSwitchPropertyTests
{
    /// <summary>The switch shows the content state only while one of its contents is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContentChanged_GoesToTheContentState() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.OneOf(null, "text").Array[1, 6],
            static (panel, contents) =>
            {
                var toggle = new ToggleSwitch { OnContent = null, OffContent = null };
                _ = ShownSamples.Place(panel, toggle);
                foreach (var content in contents)
                {
                    toggle.Content = content;
                    var expected = content is null ? "NoContent" : "HasContent";
                    if (ShownSamples.State(toggle, "NoContent", "HasContent") is { } state && state != expected)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
