// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlTreeBuilder"/>.</summary>
public sealed class HtmlTreeBuilderPropertyTests
{
    /// <summary>Checks every document has a root that holds a head and then a body or frameset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Process_AlwaysMakesAHeadAndABody() =>
        await Assert.That(static () => HtmlMarkupGenerators.Markup.Sample(static html =>
        {
            var document = HtmlDocumentParser.Parse(html);
            return document.DocumentElement?.LocalName == "html" && document.Head is not null && document.Body is not null;
        })).ThrowsNothing();
}
