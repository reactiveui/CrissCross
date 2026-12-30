// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.EditorSurfacePropertyFixtures;
using Button = Avalonia.Controls.Button;
using TopLevel = Avalonia.Controls.TopLevel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks each way of formatting changes the selected word and nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Formatting_ChangesOnlyTheSelection()
    {
        Gen.Select(Word, Word, Gen.Int[0, Ways - 1], Gen.Int[SmallestSize, LargestSize], Gen.UInt, Drawn.Of).Sample(Formats, iter: EditorSurfacePropertyFixtures.Samples * Ways, threads: 1);

        await Assert.That(new RichTextBox().ToggleBoldCommand).IsNotNull();
    }

    /// <summary>Checks a followed link is offered to the handler, then launched, and a failure reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Link_IsOfferedThenLaunched()
    {
        await Gen.Select(Word, Gen.Bool, Gen.Bool, Drawn.Of).SampleAsync(
            static async (word, isHandled, isWeb) =>
            {
                var editor = new ExposedEditor();
                var address = isWeb ? $"https://example.com/{word}" : TestAddresses.ForFile(word);
                List<string> offered = [];
                List<string> failed = [];
                editor.HyperlinkActivated += (_, e) =>
                {
                    offered.Add(e.NavigationUri);
                    e.Handled = isHandled;
                };
                editor.HyperlinkNavigationFailed += (_, e) => failed.Add(e.Message);
                editor.InvokeAutomationHyperlink(address, null);

                // An editor outside any window has nothing to launch with.
                var isLaunched = await editor.Launch(new(address)).ConfigureAwait(true);
                return Every.One(
                    offered is [var only] && only == address,
                    failed.Count == (isHandled ? 0 : 1),
                    !isLaunched);
            },
            iter: EditorSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new ExposedEditor().Templates).IsEqualTo(0);
    }
}
