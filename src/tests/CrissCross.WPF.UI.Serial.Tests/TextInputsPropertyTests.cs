// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the behavior the text boxes share.</summary>
public sealed class TextInputsPropertyTests
{
    /// <summary>The longest text typed.</summary>
    private const int Longest = 6;

    /// <summary>The placeholder shows exactly when it is enabled and the box is empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Placeholder_ShowsOnlyWhenEnabledAndEmpty()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.String[0, Longest], Gen.Bool, Drawn.Of).Sample(
                static (text, enabled) =>
                {
                    TextBox box = new() { PlaceholderEnabled = enabled };
                    box.Text = text;
                    TextInputs.UpdatePlaceholder(box);
                    return box.CurrentPlaceholderEnabled == (enabled && box.Text.Length == 0);
                },
                threads: 1);
            return true;
        }
    }
}
