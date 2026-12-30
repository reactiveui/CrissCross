// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Executors;

#if REACTIVE_SHIM
using DynamicScrollBar = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DynamicScrollBar = CrissCross.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the timeout of <see cref="DynamicScrollBar"/>.</summary>
public sealed partial class DynamicScrollBarTests
{
    /// <summary>A timeout of zero clears the active state as soon as the scrolling stops.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsInteracted_WithAZeroTimeout_ClearsAtOnce()
    {
        var bar = new DynamicScrollBar { Timeout = 0 };
        bar.IsScrolling = true;
        var whileScrolling = bar.IsInteracted;
        bar.IsScrolling = false;
        var seen = $"{whileScrolling} {bar.IsInteracted}";

        await Assert.That(seen).IsEqualTo("True False");
    }
}
