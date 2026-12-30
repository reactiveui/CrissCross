// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif
using static CrissCross.Avalonia.UI.Tests.HostileDocumentFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BbCodeParser</c>.</summary>
public sealed partial class BbCodeParserTests
{
    /// <summary>Verifies long runs of brackets and deep BBCode are read in linear time and bounded depth.</summary>
    /// <param name="cancellationToken">Stops the test when it runs too long.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Timeout(TimeAllowed)]
    public async Task HostileBbCode_IsBounded(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var brackets = new BbCodeParser(new('[', Many)).Parse();
        var nested = new BbCodeParser(Repeat("[b]", Many)).Parse();

        await Assert.That(brackets.Children).HasSingleItem();
        await Assert.That(Depth(nested)).IsEqualTo(new ControlResourceLimits().MaximumNestingDepth);
    }
}
