// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.HtmlRtfEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RtfDocumentConverter</c>.</summary>
public sealed partial class RtfDocumentConverterPropertyTests
{
    /// <summary>Checks each corner of RTF, and every prefix of it, is read or refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CornerRtf_IsReadOrRefused()
    {
        foreach (var rtf in Rtf)
        {
            for (var length = 0; length <= rtf.Length; length++)
            {
                var cut = rtf[..length];
                var whole = $"{cut}}}";
                await Assert.That(RtfDocumentConverter.TryToHtml(cut, ControlResourceLimits.Default)?.Length ?? 0).IsGreaterThanOrEqualTo(0);
                await Assert.That(RtfDocumentConverter.TryToHtml(whole, ControlResourceLimits.Default)?.Length ?? 0).IsGreaterThanOrEqualTo(0);
            }
        }

        await Assert.That(RtfDocumentConverter.TryToHtml("{\\rtf1 a}", ControlResourceLimits.Default)).Contains("a");
        await Assert.That(RtfDocumentConverter.TryToHtml("{\\rtf1 abc}", new ControlResourceLimits { MaximumRtfNestingDepth = Deepest })).Contains("abc");
        await Assert.That(RtfDocumentConverter.TryToHtml("{\\rtf1{{abc}}}", new ControlResourceLimits { MaximumRtfNestingDepth = 1 })).IsNull();
    }

    /// <summary>Checks a control word or border style one letter away from a known one is not taken for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NearMisses_AreNotTakenForKnownWords()
    {
        string[] words = ["b", "i", "ul", "ulnone", "strike", "super", "sub", "uc", "f", "fs", "cf", "highlight", "cb", "plain", "par", "line", "tab", "cell", "row", "trowd", "intbl"];
        foreach (var word in words)
        {
            for (var index = 0; index < word.Length; index++)
            {
                var near = $"{word[..index]}z{word[(index + 1)..]}";
                await Assert.That(RtfDocumentConverter.TryToHtml($"{{\\rtf1 \\{near} x}}", ControlResourceLimits.Default)).Contains("x");
            }
        }

        string[] styles = ["none", "hidden", "double", "dashed", "dotted", "solid"];
        foreach (var style in styles)
        {
            for (var index = 0; index < style.Length; index++)
            {
                var near = $"{style[..index]}z{style[(index + 1)..]}";
                var rtf = RtfDocumentConverter.ToRtf($"<table><tr><td style='border:{near}'>x</td></tr></table>");
                await Assert.That(rtf).DoesNotContain("\\brdrdash");
            }
        }

        Drawn<string, string>[] known = [new("none", "nil"), new("hidden", "nil"), new("0", "nil"), new("double", "db"), new("dashed", "dash"), new("dotted", "dot"), new("solid", "s")];
        foreach (var (style, word) in known)
        {
            await Assert.That(RtfDocumentConverter.ToRtf($"<table><tr><td style='border:{style}'>x</td></tr></table>")).Contains($"\\brdr{word}");
        }
    }
}
