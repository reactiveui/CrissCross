// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextPartsPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextHelpers</c>.</summary>
public sealed partial class RichTextHelpersPropertyTests
{
    /// <summary>Checks a text file is read only when both its stated size and its text stay within the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TextFile_IsReadOnlyWithinTheLimit()
    {
        // Each byte that is not UTF-8 reads as a replacement character of three bytes.
        await Gen.Select(Gen.Int[0, RichTextPartsPropertyFixtures.MostBytes], Gen.Bool, Gen.Int[1, MostLimit], Drawn.Of).SampleAsync(
            static async (length, isSound, limit) =>
            {
                var bytes = new byte[length];
                Array.Fill(bytes, isSound ? (byte)'a' : byte.MaxValue);
                var text = await RichTextBox.RichTextHelpers.TryReadTextAsync(
                    static () => Task.FromResult<ulong?>(null),
                    () => Task.FromResult<Stream>(new MemoryStream(bytes)),
                    limit);
                var size = isSound ? length : length * ReplacementBytes;
                return size <= limit ? text?.Length == length : text is null;
            },
            iter: RichTextPartsPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(RichTextBox.RichTextHelpers.IsSupportedTextFilePath("notes")).IsFalse();
    }

    /// <summary>Checks the formatting entries of the menu are exactly those which change how text looks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MenuHeaders_NameTheFormattingEntries()
    {
        string[] formatting = ["Bold", "Italic", "Underline", "Strikethrough", "Font", "Font Size", "Foreground", "Highlight"];
        string[] others = ["Copy", "Cut", "Paste", "Undo", string.Empty];

        Gen.Select(Gen.Int[0, formatting.Length - 1], Gen.Int[0, others.Length - 1], Drawn.Of).Sample(
            (held, other) => RichTextBox.RichTextHelpers.IsFormattingMenuHeader(formatting[held]) && !RichTextBox.RichTextHelpers.IsFormattingMenuHeader(others[other]),
            iter: RichTextPartsPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(RichTextBox.RichTextHelpers.IsFormattingMenuHeader(null)).IsFalse();
    }
}
