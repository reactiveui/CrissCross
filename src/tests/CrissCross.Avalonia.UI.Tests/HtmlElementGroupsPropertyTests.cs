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

/// <summary>Property tests for <see cref="HtmlElementGroups"/>.</summary>
public sealed class HtmlElementGroupsPropertyTests
{
    /// <summary>Checks the groups that only hold elements of HTML hold none of a drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasImpliedEnd_IsOnlyForHtml() =>
        await Assert.That(static () => Gen.Enum<HtmlTag>().Sample(static tag =>
        {
            var document = HtmlNode.CreateDocument();
            var drawing = document.CreateElement(HtmlName.Get(tag.ToString().ToLowerInvariant()), HtmlNamespaceKind.Svg, null);
            return !HtmlElementGroups.HasImpliedEnd(drawing) && !HtmlElementGroups.IsTextIntegrationPoint(drawing) && !HtmlElementGroups.Is(drawing, tag);
        })).ThrowsNothing();
}
