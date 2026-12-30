// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlNesting"/>.</summary>
public sealed class HtmlNestingPropertyTests
{
    /// <summary>The deepest document of a sample.</summary>
    private const int DeepestSample = 40;

    /// <summary>Checks nested elements are refused exactly when there are more of them than the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Check_RefusesExactlyPastTheLimit()
    {
        var names = Gen.OneOf("div", "span", "em", "section", "blockquote").Array[1, DeepestSample];

        await Assert.That(() => Gen.Select(names, Gen.Int[1, DeepestSample], Gen.Bool, Drawn.Of).Sample(
            static (elements, limit, closed) =>
            {
                var html = new StringBuilder();
                foreach (var name in elements)
                {
                    _ = html.Append('<').Append(name).Append('>');
                }

                _ = html.Append('x');
                for (var i = elements.Length - 1; closed && i >= 0; i--)
                {
                    _ = html.Append("</").Append(elements[i]).Append('>');
                }

                try
                {
                    HtmlNesting.Check(html.ToString(), new ControlResourceLimits { MaximumHtmlNestingDepth = limit });
                    return elements.Length <= limit;
                }
                catch (InvalidDataException)
                {
                    return elements.Length > limit;
                }
            })).ThrowsNothing();
    }
}
