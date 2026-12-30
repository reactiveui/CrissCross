// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="Anchor"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed partial class AnchorPropertyTests
{
    /// <summary>Clicking an anchor with no address opens nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateUri_Missing_OpensNothingWhenClicked()
    {
        var anchor = new Anchor { Content = "link" };
        using ControlHost host = new(anchor);
        var clicks = 0;
        anchor.Click += (_, _) => clicks++;

        host.Click(anchor);

        await Assert.That(clicks).IsEqualTo(1);
        await Assert.That(string.IsNullOrEmpty(anchor.NavigateUri)).IsTrue();
    }
}
