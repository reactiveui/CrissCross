// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using System.Xml.Linq;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="DocxXmlWriter"/>.</summary>
public sealed class DocxXmlWriterPropertyTests
{
    /// <summary>The most elements that one writer writes in a sample.</summary>
    private const int Most = 4;

    /// <summary>Checks each element is written as it is on its own, whatever the writer wrote before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Elements_AreWrittenAsTheyAreAlone() =>
        await Assert.That(static () => DocxXmlSamples.Documents.Array[1, Most].Sample(static documents =>
        {
            using var writer = new DocxXmlWriter();
            foreach (var xml in documents)
            {
                foreach (var element in XDocument.Parse(xml, LoadOptions.PreserveWhitespace).Root!.DescendantsAndSelf())
                {
                    var expected = Encoding.UTF8.GetBytes(element.ToString(SaveOptions.DisableFormatting));
                    var base64 = new StringBuilder();
                    writer.AppendBase64(base64, element);
                    if (!writer.Write(element).SequenceEqual(expected) || base64.ToString() != Convert.ToBase64String(expected))
                    {
                        return false;
                    }
                }
            }

            return true;
        })).ThrowsNothing();
}
