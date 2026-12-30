// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlName"/>.</summary>
public sealed class HtmlNameTests
{
    /// <summary>The length of a name that is longer than is put in small letters on the stack.</summary>
    private const int LongName = 100;

    /// <summary>A name that is shared.</summary>
    private const string Table = "table";

    /// <summary>Checks common names are shared and name their element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Get_SharesCommonNames()
    {
        await Assert.That(HtmlName.Get(Table)).IsSameReferenceAs(HtmlName.Get(Table));
        await Assert.That(HtmlName.Get(Table).Tag).IsEqualTo(HtmlTag.Table);
        await Assert.That(HtmlName.Get("foreignObject").Tag).IsEqualTo(HtmlTag.ForeignObject);
        await Assert.That(HtmlName.Get("annotation-xml").Tag).IsEqualTo(HtmlTag.AnnotationXml);
        await Assert.That(HtmlName.Get("href").Tag).IsEqualTo(HtmlTag.Unknown);
        await Assert.That(HtmlName.Get("x-y").Text).IsEqualTo("x-y");
    }

    /// <summary>Checks every element the parser knows has a name that gives it back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Get_GivesEveryTag()
    {
        foreach (var tag in Enum.GetValues<HtmlTag>())
        {
            if (tag == HtmlTag.Unknown)
            {
                continue;
            }

            var written = tag.ToString();
            var name = tag switch
            {
                HtmlTag.AnnotationXml => "annotation-xml",
                HtmlTag.ForeignObject => "foreignObject",
                _ => written.ToLowerInvariant(),
            };

            await Assert.That(HtmlName.Get(name).Tag).IsEqualTo(tag);
        }
    }

    /// <summary>Checks a name written in capitals is the shared name in small letters, however long it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLower_PutsCapitalsInSmallLetters()
    {
        var longName = new string('A', LongName);

        await Assert.That(HtmlName.GetLower("TABLE")).IsSameReferenceAs(HtmlName.Get(Table));
        await Assert.That(HtmlName.GetLower(Table)).IsSameReferenceAs(HtmlName.Get(Table));
        await Assert.That(HtmlName.GetLower("X-\u00C9").Text).IsEqualTo("x-\u00C9");
        await Assert.That(HtmlName.GetLower(longName).Text).IsEqualTo(longName.ToLowerInvariant());
    }

    /// <summary>Checks only ASCII letters are put in capitals.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Upper_ChangesAsciiLettersOnly()
    {
        var name = HtmlName.Get("a-b\u00E9");

        await Assert.That(name.Upper).IsEqualTo("A-B\u00E9");
        await Assert.That(name.Upper).IsSameReferenceAs(name.Upper);
    }
}
