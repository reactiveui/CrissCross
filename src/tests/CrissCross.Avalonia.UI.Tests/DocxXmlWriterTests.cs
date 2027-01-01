// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using System.Xml.Linq;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="DocxXmlWriter"/>.</summary>
public sealed class DocxXmlWriterTests
{
    /// <summary>Checks a short element after a long one leaves nothing of the long one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShortElement_ReplacesALongOne()
    {
        using var writer = new DocxXmlWriter();
        var first = Encoding.UTF8.GetString(writer.Write(new("long", "text \u00E9 <")));
        var second = Encoding.UTF8.GetString(writer.Write(new("a")));

        await Assert.That(first).IsEqualTo("<long>text \u00E9 &lt;</long>");
        await Assert.That(second).IsEqualTo("<a />");
    }
}
