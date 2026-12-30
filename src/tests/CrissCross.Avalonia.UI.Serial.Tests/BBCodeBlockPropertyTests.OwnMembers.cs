// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BBCodeBlock</c>.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>Checks a clicked link asks for its address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ExternalLinkRequested_GivesTheAddressOfTheLink() =>
        await Assert.That(static () => Gen.Int[0, Registration.Greatest].Sample(
            static page =>
            {
                var address = $"https://example.com/{page}";
                BBCodeBlock block = new() { BBCode = $"[url={address}]go[/url]" };
                Uri? asked = null;
                block.ExternalLinkRequested += (_, args) => asked = args.Uri;
                foreach (var inline in ((global::Avalonia.Controls.Documents.Span)block.Inlines![0]).Inlines)
                {
                    if (inline is global::Avalonia.Controls.Documents.InlineUIContainer container)
                    {
                        container.Child.RaiseEvent(new(Button.ClickEvent));
                    }
                }

                return asked == new Uri(address);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
