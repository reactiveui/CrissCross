// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a suggestion box with text that is missing.</summary>
public sealed partial class AutoSuggestBoxTests
{
    /// <summary>A box whose text is null shows an empty input, and finds its parts.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Text_Null_ShowsAnEmptyInput()
    {
        var box = new Probe { Width = BoxWidth };
        box.Text = null!;
        var seen = string.Empty;

        await TestWindow.Show(box, () => seen = $"'{box.Part().Text}'");

        await Assert.That(seen).IsEqualTo("''");
    }

    /// <summary>A chosen suggestion that has no text of its own empties the input.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OnSuggestionChosen_ItemWithoutText_EmptiesTheInput()
    {
        var box = new Probe { Width = BoxWidth };
        var seen = string.Empty;

        await TestWindow.Show(box, async () =>
        {
            box.Text = First;
            var input = box.Part();
            box.Choose(new Nameless());
            _ = await TestWindow.WaitUntil(() => input.Text.Length == 0);
            seen = $"'{input.Text}'";
        });

        await Assert.That(seen).IsEqualTo("''");
    }

    /// <summary>A suggestion whose text is missing.</summary>
    private sealed class Nameless
    {
        /// <summary>Gets the text, which there is none of.</summary>
        private static string? Missing => null;

        /// <inheritdoc/>
        public override string ToString() => Missing!;
    }
}
