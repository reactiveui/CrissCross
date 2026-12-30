// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a new <c>TabViewItem</c> holds.</summary>
public sealed class TabViewItemPropertyTests
{
    /// <summary>The most controls that one case makes.</summary>
    private const int Most = 4;

    /// <summary>No new control holds a style of its own, so the style of the library or of the application applies to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_LeavesTheStyleUnset() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<TabViewItem>(),
            Gen.Int[1, Most],
            static (made, count) =>
            {
                made.Clear();
                for (var i = 0; i < count; i++)
                {
                    made.Add(new());
                }

                return made.TrueForAll(static control => control.Style is null && control.IsEnabled);
            })).IsTrue();
}
