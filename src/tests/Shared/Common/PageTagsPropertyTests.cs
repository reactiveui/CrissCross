// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="PageTags"/>.</summary>
public sealed class PageTagsPropertyTests
{
    /// <summary>Text keeps its characters; other content gives its lower-case trimmed name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromContent_KeepsTextAndLowersOtherNames() =>
        await Assert.That(static () => Gen.String.Sample(static text =>
            PageTags.FromContent(text) == text
            && PageTags.FromContent(new StringBuilder(text)) == text.ToLowerInvariant().Trim())).ThrowsNothing();
}
