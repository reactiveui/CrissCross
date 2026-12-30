// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>TreeGridHeader</c> names its group.</summary>
public sealed class TreeGridHeaderTests
{
    /// <summary>Verifies the group is the trimmed title in lower case, the same in every culture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Title_NamesTheGroupTheSameInEveryCulture()
    {
        // Turkish lowers a capital I to a dotless one.
        var header = new TreeGridHeader { Title = "  ITEM " };
        await Assert.That(header.Group).IsEqualTo("item");
    }
}
