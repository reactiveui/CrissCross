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

/// <summary>Property tests for <see cref="DocxXmlReader"/>.</summary>
public sealed class DocxXmlReaderPropertyTests
{
    /// <summary>The most bytes of a damaged sample.</summary>
    private const int MostBytes = 60;

    /// <summary>Checks any document is the tree that the runtime loads, down to its white space and empty end tags.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_GivesTheTreeTheRuntimeLoads() =>
        await Assert.That(static () => DocxXmlSamples.Documents.Sample(static xml =>
        {
            var expected = XDocument.Parse(xml, LoadOptions.PreserveWhitespace).Root!;
            var actual = DocxXmlReader.Read(Encoding.UTF8.GetBytes(xml), ControlResourceLimits.Default);
            return XNode.DeepEquals(expected, actual)
                && actual.Parent is null
                && actual.ToString(SaveOptions.DisableFormatting) == expected.ToString(SaveOptions.DisableFormatting);
        })).ThrowsNothing();

    /// <summary>Checks a document is refused exactly when it has more elements, or deeper ones, than the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_RefusesWhatIsOverALimit() =>
        await Assert.That(static () => Gen.Select(DocxXmlSamples.Documents, Gen.Int[1, 8], Gen.Int[1, 5], Drawn.Of).Sample(static (xml, elements, depth) =>
        {
            var count = 0;
            var deepest = 0;
            foreach (var element in XDocument.Parse(xml).Root!.DescendantsAndSelf())
            {
                var level = 0;
                foreach (var _ in element.AncestorsAndSelf())
                {
                    level++;
                }

                count++;
                deepest = Math.Max(deepest, level);
            }

            var isAccepted = count <= elements && deepest <= depth;
            var limits = new ControlResourceLimits { MaximumXmlElements = elements, MaximumXmlNestingDepth = depth };
            try
            {
                return DocxXmlReader.Read(Encoding.UTF8.GetBytes(xml), limits) is not null && isAccepted;
            }
            catch (InvalidDataException)
            {
                return !isAccepted;
            }
        })).ThrowsNothing();

    /// <summary>Checks damaged bytes are read or refused, and never fail in another way.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_RefusesDamagedBytes() =>
        await Assert.That(static () => Gen.Byte.Array[0, MostBytes].Sample(static data =>
        {
            try
            {
                return DocxXmlReader.Read([.. "<a>"u8, .. data], ControlResourceLimits.Default) is not null;
            }
            catch (InvalidDataException)
            {
                return true;
            }
        })).ThrowsNothing();
}
