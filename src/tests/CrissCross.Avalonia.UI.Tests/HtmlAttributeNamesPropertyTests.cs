// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlAttributeNames"/>.</summary>
public sealed class HtmlAttributeNamesPropertyTests
{
    /// <summary>Checks a tag keeps the first of each name, whatever the number of attributes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_AgreesWithASet() =>
        await Assert.That(static () => Gen.Int[0, 30].Array[0, 60].Sample(static numbers =>
        {
            var html = new StringBuilder("<body><p");
            var expected = new StringBuilder();
            var seen = new HashSet<int>();
            for (var index = 0; index < numbers.Length; index++)
            {
                _ = html.Append(" a").Append(numbers[index]).Append('=').Append(index);
                if (seen.Add(numbers[index]))
                {
                    _ = expected.Append('a').Append(numbers[index]).Append('=').Append(index).Append(';');
                }
            }

            var element = HtmlDocumentParser.Parse(html.Append('>').ToString()).Body!.FirstElementChild!;
            var actual = new StringBuilder();
            foreach (var attribute in element.Attributes)
            {
                _ = actual.Append(attribute.Name).Append('=').Append(attribute.Value).Append(';');
            }

            return actual.ToString() == expected.ToString();
        })).ThrowsNothing();
}
