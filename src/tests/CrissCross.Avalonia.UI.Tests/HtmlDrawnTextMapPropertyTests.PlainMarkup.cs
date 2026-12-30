// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.PlainMarkupPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>HtmlDrawnTextMap</c>.</summary>
public sealed partial class HtmlDrawnTextMapPropertyTests
{
    /// <summary>Checks properly nested markup is read in one pass, with the positions a marked copy gives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NestedMarkup_IsReadInOnePass()
    {
        Flow.Sample(static html => ReadsAsMarked(html, mustBePlain: true), iter: PlainMarkupPropertyFixtures.Samples);

        await Assert.That(ReadsAsMarked(string.Empty, mustBePlain: true)).IsTrue();
        await Assert.That(ReadsAsMarked("<table><tr><td>a</td><td><table><tbody><tr><td></td><td>b</td></tr></tbody></table></td><td></td></tr></table>", mustBePlain: true)).IsTrue();
    }

    /// <summary>Checks whatever is read in one pass, from markup of any shape, has the positions a marked copy gives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMarkup_IsReadTheSameOrLeftAlone()
    {
        Broken.Sample(static html => ReadsAsMarked(html, mustBePlain: false), iter: PlainMarkupPropertyFixtures.Samples);
        HtmlDocuments.Any.Sample(static html => ReadsAsMarked(html, mustBePlain: false), iter: PlainMarkupPropertyFixtures.Samples);

        await Assert.That(HtmlDrawnTextMap.TryReadPlain("<p><p>a</p></p>", "a")).IsNull();

        // Text that starts like a character reference and then stops or differs.
        string[] references = ["&", "&a", "&ax", "&amx", "&ampx", "&l", "&lx", "&ltx", "&g", "&gx", "&gtx", "&q", "&qx", "&qux", "&quox", "&quotx", "&n", "&nx", "&nbx", "&nbsx", "&nbspx", "&x;"];
        await Assert.That(Array.TrueForAll(references, static text => ReadsAsMarked($"<p>{text}</p>", mustBePlain: false))).IsTrue();
    }
}
