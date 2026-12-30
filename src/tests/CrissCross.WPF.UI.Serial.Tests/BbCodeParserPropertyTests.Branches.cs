// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
using CrissCross.WPF.UI.Controls.BBCode;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>BbCodeParser</c>.</summary>
public sealed class BbCodeParserPropertyTests
{
    /// <summary>Closing an outer tag closes the tags still open inside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_ClosingAnOuterTag_ClosesTheInnerOnes()
    {
        var root = new BbCodeParser("[b][i]inner[/b]after").Parse();
        const int expected = 2;

        await Assert.That(root.Children.Count).IsEqualTo(expected);
    }
}
