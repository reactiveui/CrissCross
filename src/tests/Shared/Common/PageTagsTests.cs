// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="PageTags"/>.</summary>
public sealed class PageTagsTests
{
    /// <summary>Checks text is kept, other content is named in lower case, and no content gives no tag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromContent_NamesTheItemAfterItsContent()
    {
        await Assert.That(PageTags.FromContent(" Settings ")).IsEqualTo(" Settings ");
        await Assert.That(PageTags.FromContent(new Uri("HTTP://Example.TEST/Page"))).IsEqualTo("http://example.test/Page".ToLowerInvariant());
        await Assert.That(PageTags.FromContent(null)).IsEqualTo(string.Empty);
    }
}
